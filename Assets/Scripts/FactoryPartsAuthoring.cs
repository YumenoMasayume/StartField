using Unity.Entities;
using UnityEngine;

namespace StartField
{
    public class FactoryPartsAuthoring : MonoBehaviour
    {
        private class FactoryPartsAuthoringBaker : Baker<FactoryPartsAuthoring>
        {
            public override void Bake(FactoryPartsAuthoring authoring)
            {
            }
        }
    }
}