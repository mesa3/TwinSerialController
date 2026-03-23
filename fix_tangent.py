with open('src/MotionSource/References/MaleReference.cs', 'r') as f:
    content = f.read()

content = content.replace(
"""            var normal = -Vector3.Cross(_pelvisMid.position - _pelvisLeft.position, _pelvisMid.position - _pelvisRight.position).normalized;
            var tangent = Vector3.Cross(normal, _pelvisMid.position - (_pelvisLeft.position + _pelvisRight.position) / 2).normalized;
            var tangent = Vector3.Cross(normal, pelvisMid.position - (pelvidLeft.position + pelvisRight.position) / 2).normalized;""",
"""            var normal = -Vector3.Cross(_pelvisMid.position - _pelvisLeft.position, _pelvisMid.position - _pelvisRight.position).normalized;
            var tangent = Vector3.Cross(normal, _pelvisMid.position - (_pelvisLeft.position + _pelvisRight.position) / 2).normalized;"""
)

with open('src/MotionSource/References/MaleReference.cs', 'w') as f:
    f.write(content)
