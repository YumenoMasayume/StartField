using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Mathematics.Geometry;
using Unity.Transforms;

namespace StartField
{
    public partial struct FieldSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var elapsed = (float)SystemAPI.Time.ElapsedTime;
            foreach (var (field, xform) in SystemAPI.Query<RefRO<FieldComponent>, RefRW<LocalTransform>>())
            {
                var localTransform = xform.ValueRW.Rotation;
                xform.ValueRW.Rotation = quaternion.Euler(0, localTransform.value.y + 1f * SystemAPI.Time.DeltaTime, 0);
            }
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {

        }
    }
}