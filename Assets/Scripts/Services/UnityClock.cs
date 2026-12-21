using GraphNode.Foundation.Services;
using UnityEngine;

namespace GraphNode.Services
{
    public sealed class UnityClock : IClock
    {
        public bool Paused { get; set; }
        public float DeltaTime => Paused ? 0f : Time.deltaTime;
        public double RealtimeSinceStartup => Time.realtimeSinceStartupAsDouble;
    }
}
