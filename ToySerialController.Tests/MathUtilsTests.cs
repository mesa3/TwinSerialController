using UnityEngine;
using ToySerialController.Utils;
using Xunit;

namespace ToySerialController.Tests
{
    public class MathUtilsTests
    {
        [Fact]
        public void DistanceToLine_IdenticalPoints_ReturnsDistanceToPoint()
        {
            // Arrange
            var p = new Vector2(0, 5);
            var a = new Vector2(0, 0);
            var b = new Vector2(0, 0);

            // Act
            float distance = MathUtils.DistanceToLine(p, a, b);

            // Assert
            Assert.Equal(5.0f, distance, 5);
        }

        [Fact]
        public void DistanceToLine_VeryClosePoints_ReturnsDistanceToPoint()
        {
            // Arrange
            var p = new Vector2(0, 5);
            var a = new Vector2(0, 0);
            var b = new Vector2(0, 0.000001f); // Less than 0.00001f

            // Act
            float distance = MathUtils.DistanceToLine(p, a, b);

            // Assert
            Assert.Equal(5.0f, distance, 5);
        }

        [Fact]
        public void DistanceToLine_PointOnSegment_ReturnsZero()
        {
            // Arrange
            var p = new Vector2(0, 5);
            var a = new Vector2(0, 0);
            var b = new Vector2(0, 10);

            // Act
            float distance = MathUtils.DistanceToLine(p, a, b);

            // Assert
            Assert.Equal(0.0f, distance, 5);
        }

        [Fact]
        public void DistanceToLine_PointOffSegment_ReturnsDistanceToClosestPoint()
        {
            // Arrange
            var p = new Vector2(5, 15);
            var a = new Vector2(0, 0);
            var b = new Vector2(0, 10);

            // Act
            float distance = MathUtils.DistanceToLine(p, a, b);

            // b is (0, 10), p is (5, 15). Closest point on segment [a, b] is b.
            // Distance should be distance from (5, 15) to (0, 10)
            // sqrt((5-0)^2 + (15-10)^2) = sqrt(25 + 25) = sqrt(50) = 7.0710678...

            // Assert
            Assert.Equal(7.0710678f, distance, 5);
        }
    }
}
