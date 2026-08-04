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
        // Helper method to run the selected algorithm.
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

        #region Algorithm Tests

        [Test]
        public void FindNearest_BasicScenario_ReturnsCorrectDriversAndDistances([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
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
            var graph = new Graph(5, 5);
            graph.AddDriver(2, 2, 1);
            var start = new Point(2, 2);
            var result = RunAlgorithm(graph, start, 0, algo);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public void FindNearest_1x1Grid_WithDriver_ReturnsDriver([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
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
            var graph = new Graph(1, 5); 
            graph.AddDriver(0, 0, 1);
            graph.AddDriver(0, 4, 2);
            var start = new Point(0, 2);
            var result = RunAlgorithm(graph, start, 2, algo);

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result.All(r => r.distance == 2), Is.True);
            Assert.That(result.Select(r => r.driverId), Is.EquivalentTo(new[] { 1, 2 }));
        }

        #endregion

        #region Driver Management & Pathfinding Tests

        [Test]
        public void DriverManagement_AddAndRemove_UpdatesCountAndLocationCorrectly()
        {
            var graph = new Graph(5, 5);
            
            graph.AddDriver(2, 3, 10);
            Assert.That(graph.GetDriversCount(), Is.EqualTo(1));
            
            Assert.That(graph.IsOccupied(2, 3, out List<int> occupiedIds), Is.True);
            Assert.That(occupiedIds, Contains.Item(10));

            bool removed = graph.RemoveDriver(10, out Point oldLocation);
            Assert.That(removed, Is.True);
            Assert.That(oldLocation.X, Is.EqualTo(2));
            Assert.That(oldLocation.Y, Is.EqualTo(3));
            Assert.That(graph.GetDriversCount(), Is.EqualTo(0));
            
            Assert.That(graph.IsOccupied(2, 3, out List<int> emptyList), Is.False);
        }

        [Test]
        public void DriverManagement_MultipleDriversInSameCell_WorksCorrectly()
        {
            var graph = new Graph(5, 5);
            
            graph.AddDriver(2, 2, 10);
            graph.AddDriver(2, 2, 20); // Same cell, different driver
            
            Assert.That(graph.GetDriversCount(), Is.EqualTo(2));
            Assert.That(graph.IsOccupied(2, 2, out List<int> ids), Is.True);
            Assert.That(ids, Has.Count.EqualTo(2));
            Assert.That(ids, Contains.Item(10));
            Assert.That(ids, Contains.Item(20));

            // Remove one driver, the other should remain
            bool removed = graph.RemoveDriver(10, out _);
            Assert.That(removed, Is.True);
            Assert.That(graph.GetDriversCount(), Is.EqualTo(1));
            Assert.That(graph.IsOccupied(2, 2, out List<int> remainingIds), Is.True);
            Assert.That(remainingIds, Contains.Item(20));
            Assert.That(remainingIds, Does.Not.Contains(10));
        }

        [Test]
        public void FindNearest_MultipleDriversInSameCell_ReturnsAll([Values("BFS", "Dijkstra", "AStar")] string algo)
        {
            var graph = new Graph(10, 10);
            
            graph.AddDriver(5, 5, 10);
            graph.AddDriver(5, 5, 20);
            
            var start = new Point(5, 5);

            var result = RunAlgorithm(graph, start, 2, algo);

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result[0].distance, Is.EqualTo(0));
            Assert.That(result[1].distance, Is.EqualTo(0));
            Assert.That(result.Select(r => r.driverId), Is.EquivalentTo(new[] { 10, 20 }));
        }

        [Test]
        public void DriverManagement_RemoveNonExistentDriver_ReturnsFalse()
        {
            var graph = new Graph(5, 5);
            graph.AddDriver(1, 1, 5);

            bool removed = graph.RemoveDriver(99, out Point oldLocation);

            Assert.That(removed, Is.False);
            Assert.That(oldLocation.X, Is.EqualTo(-1));
            Assert.That(graph.GetDriversCount(), Is.EqualTo(1));
        }

        [Test]
        public void DriverManagement_GetDriverLocation_ReturnsCorrectPointOrNull()
        {
            var graph = new Graph(5, 5);
            graph.AddDriver(4, 2, 7);

            var location = graph.GetDriverLocation(7);
            Assert.That(location, Is.Not.Null);
            Assert.That(location.Value.X, Is.EqualTo(4));
            Assert.That(location.Value.Y, Is.EqualTo(2));

            var missingLocation = graph.GetDriverLocation(99);
            Assert.That(missingLocation, Is.Null);
        }

        [Test]
        public void GetShortestPath_BasicStraightLine_ReturnsCorrectRoute()
        {
            var graph = new Graph(5, 5);
            var start = new Point(0, 0);
            var target = new Point(0, 2);

            var route = graph.GetShortestPath(start, target);

            Assert.That(route, Has.Count.EqualTo(3));
            Assert.That(route[0], Is.EqualTo(start));
            Assert.That(route[2], Is.EqualTo(target));
        }

        [Test]
        public void GetShortestPath_LShapeRoute_ReturnsCorrectLengthAndEndpoints()
        {
            var graph = new Graph(5, 5);
            var start = new Point(0, 0);
            var target = new Point(2, 2);

            var route = graph.GetShortestPath(start, target);

            Assert.That(route, Has.Count.EqualTo(5)); 
            Assert.That(route[0], Is.EqualTo(start));
            Assert.That(route[4], Is.EqualTo(target));
            
            for (int i = 0; i < route.Count - 1; i++)
            {
                int stepDist = Math.Abs(route[i].X - route[i+1].X) + Math.Abs(route[i].Y - route[i+1].Y);
                Assert.That(stepDist, Is.EqualTo(1));
            }
        }

        [Test]
        public void GetShortestPath_StartEqualsTarget_ReturnsSinglePointRoute()
        {
            var graph = new Graph(5, 5);
            var point = new Point(3, 3);

            var route = graph.GetShortestPath(point, point);

            Assert.That(route, Has.Count.EqualTo(1));
            Assert.That(route[0], Is.EqualTo(point));
        }

        [Test]
        public void GetShortestPath_InvalidPoints_ReturnsEmptyList()
        {
            var graph = new Graph(3, 3);
            var validPoint = new Point(1, 1);
            var invalidPoint = new Point(10, 10);

            var route1 = graph.GetShortestPath(validPoint, invalidPoint);
            Assert.That(route1, Is.Empty);

            var route2 = graph.GetShortestPath(invalidPoint, validPoint);
            Assert.That(route2, Is.Empty);
        }

        #endregion
    }
}