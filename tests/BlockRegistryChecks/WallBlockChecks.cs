using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;

internal static class WallBlockChecks
{
    private sealed class TestBlockGetter : BlockGetter
    {
        private readonly Dictionary<long, BlockState> _states = new();
        public int GetHeight() => 384;
        public int GetMinY() => -64;
        public BlockState GetBlockState(BlockPos position) =>
            _states.TryGetValue(position.AsLong(), out BlockState? state)
                ? state
                : Blocks.AIR.DefaultState;
        public FluidState GetFluidState(BlockPos position) => GetBlockState(position).GetFluidState();
        public void SetBlockState(BlockPos position, BlockState state) => _states[position.AsLong()] = state;
    }

    public static void Run()
    {
        Block[] registeredWalls =
        [
            Blocks.COBBLESTONE_WALL,
            Blocks.MOSSY_COBBLESTONE_WALL,
            Blocks.BRICK_WALL,
            Blocks.PRISMARINE_WALL,
            Blocks.MOSSY_STONE_BRICK_WALL,
            Blocks.GRANITE_WALL,
            Blocks.STONE_BRICK_WALL,
            Blocks.NETHER_BRICK_WALL,
            Blocks.ANDESITE_WALL,
            Blocks.RED_NETHER_BRICK_WALL,
            Blocks.SANDSTONE_WALL,
            Blocks.END_STONE_BRICK_WALL,
            Blocks.DIORITE_WALL,
            Blocks.BLACKSTONE_WALL,
            Blocks.POLISHED_BLACKSTONE_BRICK_WALL,
            Blocks.POLISHED_BLACKSTONE_WALL,
            Blocks.TUFF_WALL,
            Blocks.POLISHED_TUFF_WALL,
            Blocks.TUFF_BRICK_WALL,
            Blocks.SULFUR_WALL,
            Blocks.CINNABAR_WALL,
            Blocks.COBBLED_DEEPSLATE_WALL,
            Blocks.POLISHED_DEEPSLATE_WALL,
            Blocks.DEEPSLATE_TILE_WALL,
            Blocks.DEEPSLATE_BRICK_WALL,
            Blocks.RESIN_BRICK_WALL,
            Blocks.RED_SANDSTONE_WALL,
            Blocks.MUD_BRICK_WALL,
            Blocks.POLISHED_SULFUR_WALL,
            Blocks.SULFUR_BRICK_WALL,
            Blocks.POLISHED_CINNABAR_WALL,
            Blocks.CINNABAR_BRICK_WALL
        ];
        Require(
            registeredWalls.Length == 32 &&
            registeredWalls.All(block =>
                block is WallBlock && block.StateDefinition.PossibleStates.Count == 324),
            "All 32 registered wall variants must use WallBlock and expose 324 states.");

        _ = Blocks.AIR;
        var wall = new WallBlock(BlockProperties.Of(), createIntrusiveRegistryHolder: false);
        wall.InitializeStateCaches();

        Require(
            wall.StateDefinition.PossibleStates.Count == 324,
            "Wall states must cover two post values, three values for each of four sides and two waterlogged values.");

        Require(
            wall.StateDefinition.Properties.Select(property => property.Name).SequenceEqual(
                new[] { "east", "north", "south", "up", "waterlogged", "west" }),
            "Wall state properties must preserve the Minecraft 26.3 sorted-name order.");

        foreach (BlockState possibleState in wall.StateDefinition.PossibleStates)
        {
            VoxelShape outline = wall.GetShape(possibleState, EmptyBlockGetter.Instance, BlockPos.Zero);
            VoxelShape collision = wall.GetCollisionShape(possibleState, EmptyBlockGetter.Instance, BlockPos.Zero);
            Require(outline is not null && collision is not null,
                "Every wall state must resolve precomputed outline and collision shapes.");
        }

        BlockState state = wall.DefaultState;
        Require(
            state.GetValue(WallBlock.UP) &&
            state.GetValue(WallBlock.EAST_WALL) == WallSide.NONE &&
            state.GetValue(WallBlock.NORTH_WALL) == WallSide.NONE &&
            state.GetValue(WallBlock.SOUTH_WALL) == WallSide.NONE &&
            state.GetValue(WallBlock.WEST_WALL) == WallSide.NONE &&
            !state.GetValue(WallBlock.WATERLOGGED),
            "The default wall state must have a post, no side connections and no waterlogging.");

        BlockState connected = state
            .SetValue(WallBlock.EAST_WALL, WallSide.LOW)
            .SetValue(WallBlock.NORTH_WALL, WallSide.TALL)
            .SetValue(WallBlock.SOUTH_WALL, WallSide.LOW)
            .SetValue(WallBlock.WEST_WALL, WallSide.TALL)
            .SetValue(WallBlock.UP, false);

        Require(
            connected.GetValue(WallBlock.EAST_WALL) == WallSide.LOW &&
            connected.GetValue(WallBlock.NORTH_WALL) == WallSide.TALL &&
            connected.GetValue(WallBlock.SOUTH_WALL) == WallSide.LOW &&
            connected.GetValue(WallBlock.WEST_WALL) == WallSide.TALL &&
            !connected.GetValue(WallBlock.UP),
            "Wall side and post properties must be independently addressable.");

        BlockState waterlogged = connected.SetValue(WallBlock.WATERLOGGED, true);
        Require(
            ReferenceEquals(waterlogged.GetFluidState(), Fluids.WATER.DefaultFluidState),
            "Waterlogged walls must expose the water source fluid state.");
        Require(
            ReferenceEquals(connected.GetFluidState(), Fluids.EMPTY.DefaultFluidState),
            "Dry walls must expose the empty fluid state.");

        Require(
            ReferenceEquals(WallBlock.GetSideProperty(Direction.EAST), WallBlock.EAST_WALL) &&
            ReferenceEquals(WallBlock.GetSideProperty(Direction.NORTH), WallBlock.NORTH_WALL) &&
            ReferenceEquals(WallBlock.GetSideProperty(Direction.SOUTH), WallBlock.SOUTH_WALL) &&
            ReferenceEquals(WallBlock.GetSideProperty(Direction.WEST), WallBlock.WEST_WALL),
            "Each horizontal direction must resolve to its matching wall-side property.");

        BlockState directional = state
            .SetValue(WallBlock.EAST_WALL, WallSide.LOW)
            .SetValue(WallBlock.NORTH_WALL, WallSide.TALL);
        BlockState rotated = directional.Rotate(Rotation.CLOCKWISE_90);
        Require(
            rotated.GetValue(WallBlock.SOUTH_WALL) == WallSide.LOW &&
            rotated.GetValue(WallBlock.EAST_WALL) == WallSide.TALL &&
            rotated.GetValue(WallBlock.NORTH_WALL) == WallSide.NONE &&
            rotated.GetValue(WallBlock.WEST_WALL) == WallSide.NONE,
            "Clockwise rotation must move each wall connection to the rotated direction.");

        BlockState counterClockwise = directional.Rotate(Rotation.COUNTERCLOCKWISE_90);
        Require(
            counterClockwise.GetValue(WallBlock.NORTH_WALL) == WallSide.LOW &&
            counterClockwise.GetValue(WallBlock.WEST_WALL) == WallSide.TALL,
            "Counterclockwise rotation must move wall connections to the counter-rotated directions.");

        BlockState halfTurn = directional.Rotate(Rotation.CLOCKWISE_180);
        Require(
            halfTurn.GetValue(WallBlock.WEST_WALL) == WallSide.LOW &&
            halfTurn.GetValue(WallBlock.SOUTH_WALL) == WallSide.TALL,
            "A half-turn must exchange both pairs of opposite wall connections.");

        BlockState leftRightMirrored = directional.Mirror(Mirror.LEFT_RIGHT);
        Require(
            leftRightMirrored.GetValue(WallBlock.EAST_WALL) == WallSide.LOW &&
            leftRightMirrored.GetValue(WallBlock.SOUTH_WALL) == WallSide.TALL &&
            leftRightMirrored.GetValue(WallBlock.NORTH_WALL) == WallSide.NONE,
            "Left-right mirroring must exchange north/south connections.");

        BlockState frontBackMirrored = directional.Mirror(Mirror.FRONT_BACK);
        Require(
            frontBackMirrored.GetValue(WallBlock.WEST_WALL) == WallSide.LOW &&
            frontBackMirrored.GetValue(WallBlock.NORTH_WALL) == WallSide.TALL &&
            frontBackMirrored.GetValue(WallBlock.EAST_WALL) == WallSide.NONE,
            "Front-back mirroring must exchange east/west connections.");

        BlockState postState = state;
        Require(
            NearlyEqual(wall.GetShape(postState, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.0) &&
            NearlyEqual(wall.GetCollisionShape(postState, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.5),
            "The wall post outline must remain one block high while its collision shape extends to 1.5 blocks.");

        BlockState lowSide = state
            .SetValue(WallBlock.UP, false)
            .SetValue(WallBlock.NORTH_WALL, WallSide.LOW);
        Require(
            NearlyEqual(wall.GetShape(lowSide, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 0.875) &&
            NearlyEqual(wall.GetCollisionShape(lowSide, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.5),
            "Low wall sides must use separate outline and collision heights.");

        BlockState tallSide = lowSide.SetValue(WallBlock.NORTH_WALL, WallSide.TALL);
        Require(
            NearlyEqual(wall.GetShape(tallSide, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.0) &&
            NearlyEqual(wall.GetCollisionShape(tallSide, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.5),
            "Tall wall sides must use the tall outline and collision heights.");

        var expectedBounds = new Dictionary<Direction, (double MinX, double MaxX, double MinZ, double MaxZ)>
        {
            [Direction.NORTH] = (0.3125, 0.6875, 0.0, 0.6875),
            [Direction.EAST] = (0.3125, 1.0, 0.3125, 0.6875),
            [Direction.SOUTH] = (0.3125, 0.6875, 0.3125, 1.0),
            [Direction.WEST] = (0.0, 0.6875, 0.3125, 0.6875)
        };
        foreach (var (direction, bounds) in expectedBounds)
        {
            BlockState sideOnly = state
                .SetValue(WallBlock.UP, false)
                .SetValue(WallBlock.GetSideProperty(direction), WallSide.LOW);
            var actual = wall.GetShape(sideOnly, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds();
            Require(
                NearlyEqual(actual.MinX, bounds.MinX) &&
                NearlyEqual(actual.MaxX, bounds.MaxX) &&
                NearlyEqual(actual.MinZ, bounds.MinZ) &&
                NearlyEqual(actual.MaxZ, bounds.MaxZ),
                $"The {direction} wall arm must match the vanilla 6/16 width and 11/16 reach.");
        }

        Require(
            !wall.IsPathfindable(state, PathComputationType.LAND) &&
            !wall.IsPathfindable(state, PathComputationType.WATER) &&
            !wall.IsPathfindable(state, PathComputationType.AIR),
            "Walls must not be pathfindable through land, water or air navigation.");
        Require(
            wall.PropagatesSkylightDown(state) &&
            !wall.PropagatesSkylightDown(waterlogged),
            "Dry walls must propagate skylight while waterlogged walls must not.");

        BlockPos wallPosition = BlockPos.Zero;
        var level = new TestBlockGetter();
        level.SetBlockState(wallPosition.North(), Blocks.STONE.DefaultState);
        BlockState northConnection = wall.UpdateConnections(state, level, wallPosition);
        Require(
            northConnection.GetValue(WallBlock.NORTH_WALL) == WallSide.LOW &&
            northConnection.GetValue(WallBlock.EAST_WALL) == WallSide.NONE &&
            northConnection.GetValue(WallBlock.UP),
            "An uncovered sturdy north neighbour must create a low connection and retain the post.");

        level.SetBlockState(wallPosition.Above(), Blocks.STONE.DefaultState);
        BlockState coveredNorthConnection = wall.UpdateConnections(state, level, wallPosition);
        Require(
            coveredNorthConnection.GetValue(WallBlock.NORTH_WALL) == WallSide.TALL,
            "A fully covered connection test region must promote the side to tall.");

        level.SetBlockState(wallPosition.South(), Blocks.STONE.DefaultState);
        BlockState oppositeConnections = wall.UpdateConnections(state, level, wallPosition);
        Require(
            oppositeConnections.GetValue(WallBlock.NORTH_WALL) == WallSide.TALL &&
            oppositeConnections.GetValue(WallBlock.SOUTH_WALL) == WallSide.TALL &&
            !oppositeConnections.GetValue(WallBlock.UP),
            "Two opposite tall wall sides must suppress the center post.");

        level.SetBlockState(wallPosition.North(), wall.DefaultState);
        BlockState wallToWallConnection = wall.UpdateConnections(state, level, wallPosition);
        Require(
            wallToWallConnection.GetValue(WallBlock.NORTH_WALL) != WallSide.NONE,
            "Adjacent wall blocks must connect even when their side face is not sturdy.");

        level.SetBlockState(wallPosition.North(), Blocks.IRON_BARS.DefaultState);
        BlockState ironBarsConnection = wall.UpdateConnections(state, level, wallPosition);
        Require(
            ironBarsConnection.GetValue(WallBlock.NORTH_WALL) != WallSide.NONE,
            "Walls must connect to iron bars even when their side face is not sturdy.");

        var gate = new FenceGateBlock(BlockProperties.Of(), createIntrusiveRegistryHolder: false);
        gate.InitializeStateCaches();
        level.SetBlockState(
            wallPosition.North(),
            gate.DefaultState.SetValue(FenceGateBlock.FACING, Direction.EAST));
        BlockState fenceGateConnection = wall.UpdateConnections(state, level, wallPosition);
        Require(
            fenceGateConnection.GetValue(WallBlock.NORTH_WALL) != WallSide.NONE,
            "Walls must connect to fence gates whose facing axis matches the connecting side.");

        level.SetBlockState(
            wallPosition.North(),
            gate.DefaultState.SetValue(FenceGateBlock.FACING, Direction.NORTH));
        BlockState parallelFenceGate = wall.UpdateConnections(state, level, wallPosition);
        Require(
            parallelFenceGate.GetValue(WallBlock.NORTH_WALL) == WallSide.NONE,
            "Walls must not connect to fence gates whose facing axis is parallel to the connecting side.");

        Block wallBlock = wall;
        BlockState unchangedOnBottomUpdate = wallBlock.UpdateShape(state, level, wallPosition, Direction.DOWN);
        Require(
            ReferenceEquals(unchangedOnBottomUpdate, state),
            "A downward neighbour update must preserve the wall state.");

        level.SetBlockState(wallPosition.Above(), wall.DefaultState);
        BlockState stackedWall = wall.UpdateConnections(state, level, wallPosition);
        Require(
            stackedWall.GetValue(WallBlock.UP),
            "A wall directly above with its post enabled must force the lower wall post.");

        level.SetBlockState(wallPosition.Above(), Blocks.AIR.DefaultState);
        level.SetBlockState(wallPosition.North(), Blocks.STONE.DefaultState);
        level.SetBlockState(wallPosition.South(), Blocks.STONE.DefaultState);
        Holder<Block>.Reference airHolder = Blocks.AIR.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Air must have a built-in holder for tag override tests.");
        var wallPostOverride = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.WallPostOverride,
                new Holder<Block>[] { airHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(wallPostOverride).Apply();
        try
        {
            BlockState overriddenPost = wall.UpdateConnections(state, level, wallPosition);
            Require(
                overriddenPost.GetValue(WallBlock.UP),
                "A block in wall_post_override must force the center post even without a covering shape.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        level.SetBlockState(wallPosition.Above(), Blocks.AIR.DefaultState);
        level.SetBlockState(wallPosition.North(), Blocks.STONE.DefaultState);
        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for leaf-exception tests.");
        var leavesTag = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.Leaves,
                new Holder<Block>[] { stoneHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(leavesTag).Apply();
        try
        {
            BlockState leavesException = wall.UpdateConnections(state, level, wallPosition);
            Require(
                leavesException.GetValue(WallBlock.NORTH_WALL) == WallSide.NONE,
                "A sturdy block tagged as leaves must be excluded from wall connections.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        level.SetBlockState(wallPosition.North(), Blocks.AIR.DefaultState);
        Holder<Block>.Reference wallHolder = Blocks.AIR.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Air must have a built-in holder for wall-tag tests.");
        var wallsTag = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.Walls,
                new Holder<Block>[] { wallHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(wallsTag).Apply();
        try
        {
            BlockState taggedWallConnection = wall.UpdateConnections(state, level, wallPosition);
            Require(
                taggedWallConnection.GetValue(WallBlock.NORTH_WALL) == WallSide.LOW,
                "A neighbour in the walls tag must connect even without a sturdy face.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        level.SetBlockState(wallPosition.North(), Blocks.IRON_BARS.DefaultState);
        level.SetBlockState(wallPosition.Above(), Blocks.STONE.DefaultState);

        Holder<Block>.Reference taggedBarHolder = Blocks.AIR.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Air must have a built-in holder for wall bars-tag tests.");
        var barsTag = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.Bars,
                new Holder<Block>[] { taggedBarHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(barsTag).Apply();
        try
        {
            BlockState taggedBarsConnection = wall.UpdateConnections(state, level, wallPosition);
            Require(
                taggedBarsConnection.GetValue(WallBlock.NORTH_WALL) != WallSide.NONE,
                "Walls must connect to neighbours in the bars tag without requiring a sturdy face.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        BlockState placedWall = wall.CreatePlacementState(level, wallPosition, waterlogged: true);
        Require(
            placedWall.GetValue(WallBlock.WATERLOGGED) &&
            placedWall.GetValue(WallBlock.NORTH_WALL) != WallSide.NONE,
            "Placement must preserve waterlogging and derive neighbour connections.");

        BlockState updatedFromSide = wallBlock.UpdateShape(state, level, wallPosition, Direction.NORTH);
        Require(
            updatedFromSide.GetValue(WallBlock.NORTH_WALL) != WallSide.NONE,
            "A horizontal neighbour update must recompute wall connections.");

        BlockState preservedEast = state.SetValue(WallBlock.EAST_WALL, WallSide.TALL);
        BlockState updatedSingleSide = wallBlock.UpdateShape(
            preservedEast,
            level,
            wallPosition,
            Direction.NORTH);
        Require(
            updatedSingleSide.GetValue(WallBlock.EAST_WALL) == WallSide.TALL &&
            updatedSingleSide.GetValue(WallBlock.NORTH_WALL) != WallSide.NONE,
            "A horizontal wall update must preserve unrelated connection flags.");

        BlockState oppositeLowSides = state
            .SetValue(WallBlock.NORTH_WALL, WallSide.LOW)
            .SetValue(WallBlock.SOUTH_WALL, WallSide.LOW);
        BlockState updatedTop = wallBlock.UpdateShape(
            oppositeLowSides,
            level,
            wallPosition,
            Direction.UP);
        Require(
            updatedTop.GetValue(WallBlock.NORTH_WALL) == WallSide.TALL &&
            updatedTop.GetValue(WallBlock.SOUTH_WALL) == WallSide.TALL &&
            !updatedTop.GetValue(WallBlock.UP),
            "An upward update must recalculate side heights and suppress the post for opposite tall sides.");

        BlockState updatedFromAbove = wallBlock.UpdateShape(waterlogged, level, wallPosition, Direction.UP);
        Require(
            updatedFromAbove.GetValue(WallBlock.WATERLOGGED) &&
            updatedFromAbove.GetValue(WallBlock.NORTH_WALL) != WallSide.NONE,
            "An upward neighbour update must recompute connections without clearing waterlogging.");

        RequireThrows<ArgumentException>(
            () => WallBlock.GetSideProperty(Direction.UP),
            "Vertical directions must not resolve to wall-side properties.");
    }

    private static bool NearlyEqual(double actual, double expected) =>
        Math.Abs(actual - expected) < 1.0E-6;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void RequireThrows<TException>(Action action, string message)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException(message);
    }
}
