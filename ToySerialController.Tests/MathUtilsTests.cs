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

        [Fact]
        public void ClipLine_FullyInside_ReturnsTrueAndOriginalPoints()
        {
            var rect = new Rect(0, 0, 10, 10);
            var p1 = new Vector2(2, 2);
            var p2 = new Vector2(8, 8);
            var expectedP1 = p1;
            var expectedP2 = p2;

            bool result = CurveEditor.Utils.MathUtils.ClipLine(rect, ref p1, ref p2);

            Assert.True(result);
            Assert.Equal(expectedP1.x, p1.x);
            Assert.Equal(expectedP1.y, p1.y);
            Assert.Equal(expectedP2.x, p2.x);
            Assert.Equal(expectedP2.y, p2.y);
        }

        [Fact]
        public void ClipLine_FullyOutside_ReturnsFalse()
        {
            var rect = new Rect(0, 0, 10, 10);
            var p1 = new Vector2(12, 12);
            var p2 = new Vector2(18, 18);

            bool result = CurveEditor.Utils.MathUtils.ClipLine(rect, ref p1, ref p2);

            Assert.False(result);
        }

        [Fact]
        public void ClipLine_PartiallyInside_CutsPoints()
        {
            var rect = new Rect(0, 0, 10, 10);
            var p1 = new Vector2(-5, 5);
            var p2 = new Vector2(5, 5);

            bool result = CurveEditor.Utils.MathUtils.ClipLine(rect, ref p1, ref p2);

            Assert.True(result);
            Assert.Equal(0, p1.x);
            Assert.Equal(5, p1.y);
            Assert.Equal(5, p2.x);
            Assert.Equal(5, p2.y);
        }

        [Fact]
        public void Intersect_OverlappingRects_ReturnsIntersection()
        {
            var r1 = new Rect(0, 0, 10, 10);
            var r2 = new Rect(5, 5, 10, 10);

            var result = CurveEditor.Utils.MathUtils.Intersect(r1, r2);

            Assert.NotNull(result);
            Assert.Equal(5, result.Value.x);
            Assert.Equal(5, result.Value.y);
            Assert.Equal(5, result.Value.width);
            Assert.Equal(5, result.Value.height);
        }

        [Fact]
        public void Intersect_NonOverlappingRects_ReturnsNull()
        {
            var r1 = new Rect(0, 0, 10, 10);
            var r2 = new Rect(20, 20, 10, 10);

            var result = CurveEditor.Utils.MathUtils.Intersect(r1, r2);

            Assert.Null(result);
        }
    }
}
