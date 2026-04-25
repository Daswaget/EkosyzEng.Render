using Arch.Core;
using EkosyzEng.Core.ECS.Components;
using EkosyzEng.Core.Systems;
using EkosyzEng.Render.ECS.Components;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace EkosyzEng.Render.ECS.Systems;

public class Camera2DSyncSystem(World world, IReadOnlyList<Camera2D> cameras) : BaseSystem
{
    private readonly QueryDescription queryDescription = new QueryDescription()
        .WithAll<Camera2DState>()
        .WithNone<Deactivated>();

    public World World { get; } = world ?? throw new ArgumentNullException(nameof(world));
    public IReadOnlyList<Camera2D> Cameras { get; } = cameras ?? throw new ArgumentNullException(nameof(cameras));

    public override void Update()
    {
        Query query = World.Query(in queryDescription);

        foreach (ref Chunk chunk in query.GetChunkIterator())
        {
            ref Camera2DState component = ref chunk.GetFirst<Camera2DState>();
            foreach (int entity in chunk)
            {
                ref Camera2DState camera2DRef = ref Unsafe.Add(ref component, entity);

                Camera2D camera = Cameras[camera2DRef.Index];

                camera.Position = camera2DRef.Position;
                camera.Zoom = camera2DRef.Zoom;
                camera.Rotation = camera2DRef.Rotation;
            }
        }
    }
}
