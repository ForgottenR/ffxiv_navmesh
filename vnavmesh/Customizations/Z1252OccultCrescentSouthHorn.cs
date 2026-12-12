using DotRecast.Detour;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;

namespace Navmesh.Customizations;

[CustomizationTerritory(1252)]
internal class Z1252OccultCrescentSouthHorn : NavmeshCustomization
{
    public override int Version => 7;

    public override void CustomizeScene(SceneExtractor scene)
    {
        if (scene.Meshes.TryGetValue("bg/ex5/03_ocn_o6/btl/o6b1/collision/o6b1_a5_stc02.pcb", out var mesh))
        {
            // bottom stair of second-tier staircase around SW tower is too steep even though it's <55 degrees, probably because of rasterization bs, extend it outward by 1y to make slope more gradual
            var verts = CollectionsMarshal.AsSpan(mesh.Parts[221].Vertices);
            verts[8].X += 1;
            verts[16].X += 1;
        }

        if (scene.Meshes.TryGetValue("bg/ex5/03_ocn_o6/btl/o6b1/collision/o6b1_a2_rui06.pcb", out var ruin))
        {
            // The outer rim is only 0.5y above quantized ground but 0.6y above real ground.
            // Raise the collision lip so the low-obstacle filter cannot turn it into a step.
            // The lip itself is not a walking surface; the interior floor stays at 6.5y.
            Vector3 targetCenter = new(-168f, 6.5f, -612f);
            var instance = ruin.Instances
                .OrderBy(i => Vector3.DistanceSquared(i.WorldTransform.Row3, targetCenter))
                .First();
            if (Vector3.DistanceSquared(instance.WorldTransform.Row3, targetCenter) > 1f)
            {
                return;
            }

            SceneExtractor.Mesh targetRuin = new()
            {
                Parts = ruin.Parts.Select(part => new SceneExtractor.MeshPart
                {
                    Vertices = [.. part.Vertices],
                    Primitives = [.. part.Primitives],
                }).ToList(),
                Instances = [instance],
                MeshType = ruin.MeshType,
            };
            ruin.Instances.Remove(instance);
            scene.Meshes["south-horn-wanderers-haven-ruin"] = targetRuin;

            Matrix4x4 world = instance.WorldTransform.FullMatrix();
            if (!Matrix4x4.Invert(world, out Matrix4x4 inverse))
            {
                return;
            }

            foreach (var part in targetRuin.Parts)
            {
                for (var i = 0; i < part.Vertices.Count; i++)
                {
                    Vector3 vertex = instance.WorldTransform.TransformCoordinate(part.Vertices[i]);
                    if (vertex.Y >= 6.69f)
                    {
                        vertex.Y = 7.2f;
                        part.Vertices[i] = Vector3.Transform(vertex, inverse);
                    }
                }

                part.Primitives.RemoveAll(primitive =>
                    instance.WorldTransform.TransformCoordinate(part.Vertices[primitive.V1]).Y >= 6.69f
                    && instance.WorldTransform.TransformCoordinate(part.Vertices[primitive.V2]).Y >= 6.69f
                    && instance.WorldTransform.TransformCoordinate(part.Vertices[primitive.V3]).Y >= 6.69f);
            }
        }
    }

    public override void CustomizeSettings(DtNavMeshCreateParams config)
    {
        // eldergrowth to south fates
        config.AddOffMeshConnection(new Vector3(295.64f, 101.79f, 322.61f), new Vector3(293.91f, 82.02f, 355.45f));

        // eldergrowth to south fates (2)
        config.AddOffMeshConnection(new Vector3(307.39f, 102.88f, 311.06f), new Vector3(339.73f, 69.75f, 321.51f));

        // eldergrowth to south fates (3)
        config.AddOffMeshConnection(new Vector3(309.04f, 102.88f, 314.50f), new Vector3(321.17f, 76.74f, 335.64f));

        // eldergrowth to middle east
        config.AddOffMeshConnection(new Vector3(331.43f, 96.00f, 111.11f), new Vector3(342.42f, 88.90f, 91.92f));

        // purple chest route
        config.AddOffMeshConnection(new Vector3(-337.27f, 47.34f, -419.95f), new Vector3(-333.29f, 7.06f, -451.97f));

        // The Wanderer's Haven aetheryte platform to beach
        config.AddOffMeshConnection(new Vector3(-175.51f, 6.5f, -607.24f), new Vector3(-183.04f, 3.85f, -607.21f));

        // The Wanderer's Haven first platform to shallows (south)
        config.AddOffMeshConnection(new Vector3(-416f, 3.8f, -562.77f), new Vector3(-439.071f, -0.3f, -556.1f));

        // The Wanderer's Haven vertical path to shallows (south)
        config.AddOffMeshConnection(new Vector3(-500.08f, 3.5f, -552.53f), new Vector3(-509.95f, -0.3f, -552.91f));

        // Top of Heath Cliff (Brain Drain) to Beach (Cursed Concern)
        config.AddOffMeshConnection(new Vector3(5.23f, 106.65f, -390.92f), new Vector3(16.14f, 25.44f, -437.46f));

        // From Times Bygone drop
        config.AddOffMeshConnection(new Vector3(-801.5f, 53.95f, 313.05f), new Vector3(-799.7f, 46.73f, 299.39f));

        // Shadowed City roof drop 1
        config.AddOffMeshConnection(new Vector3(778.16f, 110f, 533.72f), new Vector3(770.54f, 80.3f, 534.08f));

        // Shadowed City roof drop 2
        config.AddOffMeshConnection(new Vector3(831.25f, 98f, 722.47f), new Vector3(822.42f, 80f, 722.53f));
    }
}
