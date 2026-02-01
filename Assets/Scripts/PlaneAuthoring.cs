using Unity.Entities;
using UnityEngine;

namespace StartField
{
    public class PlaneAuthoring : MonoBehaviour
    {
        private class PlaneAuthoringBaker : Baker<PlaneAuthoring>
        {
            public override void Bake(PlaneAuthoring authoring)
            {
                var data = new FieldComponent();
                AddComponent(GetEntity(TransformUsageFlags.Dynamic), data);
            }
        }
    }
}