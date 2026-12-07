using System;
using System.Collections.Generic;

namespace InvisibleWars
{
    public enum BoardSpace
    {
        Start, Fork, UpperRoute, LowerRoute, Rejoin, Boss
    }

    public sealed class BoardRun
    {
        private static readonly BoardSpace[] StartExits = { BoardSpace.Fork };
        private static readonly BoardSpace[] ForkExits = { BoardSpace.UpperRoute, BoardSpace.LowerRoute };
        private static readonly BoardSpace[] RouteExits = { BoardSpace.Rejoin };
        private static readonly BoardSpace[] RejoinExits = { BoardSpace.Boss };

        private BoardSpace? chosenRoute;

        public BoardSpace Position { get; private set; } = BoardSpace.Start;
        public int RemainingSteps { get; private set; }
        public bool Finished => Position == BoardSpace.Boss;
        public bool CanRoll => !Finished && RemainingSteps == 0;
        public bool NeedsRoute => Position == BoardSpace.Fork && RemainingSteps > 0 && !chosenRoute.HasValue;

        public static IReadOnlyList<BoardSpace> Exits(BoardSpace space) => space switch
        {
            BoardSpace.Start => StartExits,
            BoardSpace.Fork => ForkExits,
            BoardSpace.UpperRoute or BoardSpace.LowerRoute => RouteExits,
            BoardSpace.Rejoin => RejoinExits,
            _ => Array.Empty<BoardSpace>()
        };

        public bool TryRoll(int result)
        {
            if (!CanRoll || result is < 1 or > 6)
                return false;

            RemainingSteps = result;
            return true;
        }

        public bool TryChooseRoute(BoardSpace route)
        {
            if (!NeedsRoute || route is not (BoardSpace.UpperRoute or BoardSpace.LowerRoute))
                return false;

            chosenRoute = route;
            return true;
        }

        public bool TryStep(out BoardSpace destination)
        {
            destination = Position;
            if (RemainingSteps == 0 || NeedsRoute)
                return false;

            Position = destination = chosenRoute ?? Exits(Position)[0];
            chosenRoute = null;
            RemainingSteps = Finished ? 0 : RemainingSteps - 1;
            return true;
        }
    }
}
