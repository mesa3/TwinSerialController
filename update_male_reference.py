import re

with open('src/MotionSource/References/MaleReference.cs', 'r') as f:
    content = f.read()

# Add fields
fields = """
        private CapsuleCollider _gen1Collider;
        private CapsuleCollider _gen2Collider;
        private CapsuleCollider _gen3aCollider;
        private CapsuleCollider _gen3bCollider;
        private Transform _pelvisRight;
        private Transform _pelvisLeft;
        private Transform _pelvisMid;

        private SuperController"""
content = content.replace('        private SuperController', fields)

# Clear fields in MaleChooserCallback
clear_fields = """
            _maleAtom = Controller.GetAtomByUid(s);
            _gen1Collider = null;
            _gen2Collider = null;
            _gen3aCollider = null;
            _gen3bCollider = null;
            _pelvisRight = null;
            _pelvisLeft = null;
            _pelvisMid = null;
            MaleChooser.valNoCallback"""
content = content.replace('            _maleAtom = Controller.GetAtomByUid(s);\n            MaleChooser.valNoCallback', clear_fields)

# Update Update()
update_body = """            if (_maleAtom == null || !_maleAtom.on)
                return false;

            _gen1Collider = _gen1Collider ?? _maleAtom.GetComponentByName<CapsuleCollider>("AutoColliderGen1Hard");
            _gen2Collider = _gen2Collider ?? _maleAtom.GetComponentByName<CapsuleCollider>("AutoColliderGen2Hard");
            _gen3aCollider = _gen3aCollider ?? _maleAtom.GetComponentByName<CapsuleCollider>("AutoColliderGen3aHard");
            _gen3bCollider = _gen3bCollider ?? _maleAtom.GetComponentByName<CapsuleCollider>("AutoColliderGen3bHard");

            if (_gen1Collider == null || _gen2Collider == null || _gen3aCollider == null || _gen3bCollider == null)
                return false;

            var gen1Transform = _gen1Collider.transform;
            var gen1Position = gen1Transform.position - gen1Transform.up * (_gen1Collider.height / 2 - _gen1Collider.radius - PenisBaseOffset.val);
            var gen2Position = _gen2Collider.transform.position;
            var gen3aPosition = _gen3aCollider.transform.position;
            var gen3bPosition = _gen3bCollider.transform.position + _gen3bCollider.transform.right * _gen3bCollider.radius;

            Up = gen1Transform.up;
            Right = -gen1Transform.forward;
            Forward = gen1Transform.right;
            Position = gen1Position;
            Radius = _gen2Collider.radius;
            Length = Vector3.Distance(gen1Position, gen2Position) + Vector3.Distance(gen2Position, gen3aPosition) + Vector3.Distance(gen3aPosition, gen3bPosition);

            if (_pelvisRight == null) _pelvisRight = _maleAtom.GetComponentByName<Collider>("AutoColliderpelvisFR3Joint")?.transform;
            if (_pelvisLeft == null) _pelvisLeft = _maleAtom.GetComponentByName<Collider>("AutoColliderpelvisFL3Joint")?.transform;
            if (_pelvisMid == null) _pelvisMid = _maleAtom.GetComponentByName<Transform>("AutoColliderpelvisF1")?.GetComponentByName<Collider>("AutoColliderpelvisF4Joint")?.transform;

            if (StaticPlaneNormalToggle.val)
            {
                PlaneNormal = _staticPlaneNormal;
                PlaneTangent = _customPlaneTangent;
            }
            else if (_pelvisRight == null || _pelvisLeft == null || _pelvisMid == null)
            {
                PlaneNormal = Up;
                PlaneTangent = Right;
            }
            else
            {
                PlaneNormal = -Vector3.Cross(_pelvisMid.position - _pelvisLeft.position, _pelvisMid.position - _pelvisRight.position).normalized;
                PlaneTangent = Vector3.Cross(PlaneNormal, _pelvisMid.position - (_pelvisLeft.position + _pelvisRight.position) / 2).normalized;
            }

            return true;"""

old_update_body_pattern = r"            if \(_maleAtom == null \|\| !_maleAtom\.on\)\s+return false;\s+var gen1Collider.*?\s+return true;"
content = re.sub(old_update_body_pattern, update_body, content, flags=re.DOTALL)


# Update SetStaticPlaneNormalFromCurrent()
static_body = """            if (_maleAtom == null)
                return;

            if (_pelvisRight == null) _pelvisRight = _maleAtom.GetComponentByName<Collider>("AutoColliderpelvisFR3Joint")?.transform;
            if (_pelvisLeft == null) _pelvisLeft = _maleAtom.GetComponentByName<Collider>("AutoColliderpelvisFL3Joint")?.transform;
            if (_pelvisMid == null) _pelvisMid = _maleAtom.GetComponentByName<Transform>("AutoColliderpelvisF1")?.GetComponentByName<Collider>("AutoColliderpelvisF4Joint")?.transform;

            if (_pelvisRight == null || _pelvisLeft == null || _pelvisMid == null)
                return;

            var normal = -Vector3.Cross(_pelvisMid.position - _pelvisLeft.position, _pelvisMid.position - _pelvisRight.position).normalized;
            var tangent = Vector3.Cross(normal, _pelvisMid.position - (_pelvisLeft.position + _pelvisRight.position) / 2).normalized;"""

old_static_body_pattern = r"            if \(_maleAtom == null\)\s+return;\s+var pelvisRight.*?\.normalized;"
content = re.sub(old_static_body_pattern, static_body, content, flags=re.DOTALL)


with open('src/MotionSource/References/MaleReference.cs', 'w') as f:
    f.write(content)
