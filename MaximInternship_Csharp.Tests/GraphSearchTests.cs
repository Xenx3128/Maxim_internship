using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using MaximInternship_Csharp.DriverLocate;

namespace DriverLocate.Tests
{
    [TestFixture]
    public class GraphAlgorithmsTests
    {
        /// Helper method to run the selected algorithm.
        private List<(int driverId, int distance)> RunAlgorithm(Graph graph, Point start, int count, string algo)
        {
            switch (algo)
            {
                case "BFS":
                    return graph.FindNearestBFS(start, count);
                case "Dijkstra":
                    return graph.FindNearestDijkstra(start, count);
                case "AStar":
                    return graph.FindNearestAStar(start, count);
                default:
                    throw new ArgumentException("Unknown algorithm");
            }
        }

        [Test]
        public void FindNearest_BasicScenario_ReturnsCorrectDriversAndDistances([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
            // Basic scenario, small map with multiple drivers
            var graph = new Graph(10, 10);
            graph.AddDriver(5, 5, 1); // dist 0
            graph.AddDriver(6, 5, 2); // dist 1
            graph.AddDriver(5, 7, 3); // dist 2
            graph.AddDriver(0, 0, 4); // dist 10
            graph.AddDriver(9, 9, 5); // dist 8

            var start = new Point(5, 5);

            var result = RunAlgorithm(graph, start, 3, algo);

            Assert.That(result, Has.Count.EqualTo(3));
            Assert.That(result[0].driverId, Is.EqualTo(1));
            Assert.That(result[0].distance, Is.EqualTo(0));
            Assert.That(result[1].driverId, Is.EqualTo(2));
            Assert.That(result[1].distance, Is.EqualTo(1));
            Assert.That(result[2].driverId, Is.EqualTo(3));
            Assert.That(result[2].distance, Is.EqualTo(2));
        }

        [Test]
        public void FindNearest_MultipleDriversAtSameDistance_ReturnsCorrectCount([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
            // Checks that the algorithm correctly handles the situation when multiple drivers are at the same distance
            var graph = new Graph(10, 10);
            graph.AddDriver(5, 6, 1); // dist 1
            graph.AddDriver(5, 4, 2); // dist 1
            graph.AddDriver(6, 5, 3); // dist 1
            graph.AddDriver(4, 5, 4); // dist 1
            graph.AddDriver(0, 0, 5); // dist 10
            
            var start = new Point(5, 5);

            var result = RunAlgorithm(graph, start, 2, algo);

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result.All(r => r.distance == 1), Is.True);
        }

        [Test]
        public void FindNearest_NoDrivers_ReturnsEmptyList([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
            var graph = new Graph(5, 5);
            var start = new Point(2, 2);

            var result = RunAlgorithm(graph, start, 5, algo);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void FindNearest_FewerDriversThanRequested_ReturnsAvailableDrivers([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
            // Requesting 5, but there is only 1 on the map
            var graph = new Graph(5, 5);
            graph.AddDriver(0, 0, 1);
            var start = new Point(4, 4);

            var result = RunAlgorithm(graph, start, 5, algo);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].driverId, Is.EqualTo(1));
            Assert.That(result[0].distance, Is.EqualTo(8));
        }

        [Test]
        public void FindNearest_StartOnDriver_ReturnsZeroDistance([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
            // Order and driver are at the same point
            var graph = new Graph(5, 5);
            graph.AddDriver(2, 2, 42);
            var start = new Point(2, 2);

            var result = RunAlgorithm(graph, start, 1, algo);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].driverId, Is.EqualTo(42));
            Assert.That(result[0].distance, Is.EqualTo(0));
        }

        [Test]
        public void FindNearest_RequestZeroCount_ReturnsEmpty([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
            // Requesting 0 drivers
            var graph = new Graph(5, 5);
            graph.AddDriver(2, 2, 1);
            var start = new Point(2, 2);

            var result = RunAlgorithm(graph, start, 0, algo);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void FindNearest_1x1Grid_WithDriver_ReturnsDriver([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
            // Minimum possible grid
            var graph = new Graph(1, 1);
            graph.AddDriver(0, 0, 1);
            var start = new Point(0, 0);

            var result = RunAlgorithm(graph, start, 1, algo);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].distance, Is.EqualTo(0));
        }

        [Test]
        public void FindNearest_1x1Grid_NoDriver_ReturnsEmpty([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
            var graph = new Graph(1, 1);
            var start = new Point(0, 0);

            var result = RunAlgorithm(graph, start, 1, algo);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void FindNearest_LinearGrid_1xN_CalculatesCorrectly([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
            // Checks that the algorithm does not go out of bounds on narrow grids (N=1)
            var graph = new Graph(1, 5); // 1 column, 5 rows
            graph.AddDriver(0, 0, 1);
            graph.AddDriver(0, 4, 2);
            var start = new Point(0, 2);

            var result = RunAlgorithm(graph, start, 2, algo);

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result.All(r => r.distance == 2), Is.True);
            Assert.That(result.Select(r => r.driverId), Is.EquivalentTo(new[] { 1, 2 }));
        }
    }
}