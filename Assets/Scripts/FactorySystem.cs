using Unity.Burst;
using Unity.Entities;

namespace StartField
{
    public partial struct FactorySystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var elapsed = SystemAPI.Time.ElapsedTime;

        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {

        }
    }
}