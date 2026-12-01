using Asteria.Core;
using Asteria.World;
using Asteria.World.Pathfinding;

namespace Asteria.Content.Blocks;

/// <summary>
/// Shared support, neighbour-removal, skylight and pathfinding behavior for vegetation.
/// Random growth and item interactions are implemented by concrete plant blocks.
/// </summary>
public abstract class VegetationBlock : Block
{
    protected VegetationBlock(BlockProperties properties, bool createIntrusiveRegistryHolder = true)
        : base(properties, createIntrusiveRegistryHolder)
    {
    }

    public virtual bool MayPlaceOn(BlockState state, BlockGetter level, BlockPos position) =>
        state.Is(BlockTags.SupportsVegetation);

    public override bool CanSurvive(BlockState state, BlockGetter level, BlockPos position)
    {
        BlockPos below = position.Below();
        return MayPlaceOn(level.GetBlockState(below), level, below);
    }

    public BlockState UpdateShape(BlockState state, BlockGetter level, BlockPos position) =>
        CanSurvive(state, level, position)
            ? state
            : Blocks.AIR.DefaultState;

    public override bool PropagatesSkylightDown(BlockState state) =>
        state.GetFluidState().IsEmpty();

    public override bool IsPathfindable(BlockState state, PathComputationType type) =>
        type == PathComputationType.AIR && !HasCollision ||
        base.IsPathfindable(state, type);
}
