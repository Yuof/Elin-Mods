using System;
using System.Linq.Expressions;
using System.Reflection;

namespace Elin_AutoExplore.Flood
{
    /// <summary>
    /// Resolves Cell.IsPathBlocked across game versions whose signatures differ.
    /// Nightly (decompiled commit a50c9cf) inserted a leading IPathfindWalker
    /// parameter — bool IsPathBlocked(IPathfindWalker, MoveType) — while stable is
    /// bool IsPathBlocked(MoveType). Calling either directly hard-binds the compiled
    /// mod to one DLL and throws MissingMethodException on the other. We bind whichever
    /// overload exists at runtime through a compiled delegate, so a single build runs
    /// on both. The walker is passed when the method accepts it (nightly uses it to let
    /// astral bodies bypass some blocked cells) and ignored otherwise.
    /// </summary>
    internal static class CellPath
    {
        private static readonly Func<Cell, Chara, PathManager.MoveType, bool> _isPathBlocked = Build();

        public static bool IsPathBlocked(Cell cell, Chara walker, PathManager.MoveType move)
            => _isPathBlocked(cell, walker, move);

        private static Func<Cell, Chara, PathManager.MoveType, bool> Build()
        {
            MethodInfo m = typeof(Cell).GetMethod(
                "IsPathBlocked",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (m == null)
                throw new MissingMethodException("Cell.IsPathBlocked not found on this game version.");

            ParameterInfo[] ps = m.GetParameters();
            var cellP = Expression.Parameter(typeof(Cell), "cell");
            var walkerP = Expression.Parameter(typeof(Chara), "walker");
            var moveP = Expression.Parameter(typeof(PathManager.MoveType), "move");

            Expression call;
            if (ps.Length == 2)
            {
                // Nightly: (IPathfindWalker walker, MoveType move). Upcast Chara to the
                // walker interface type read off the live method, so we never reference
                // the type name at compile time.
                Expression walkerArg = Expression.Convert(walkerP, ps[0].ParameterType);
                call = Expression.Call(cellP, m, walkerArg, moveP);
            }
            else
            {
                // Stable: (MoveType move). Walker is unused.
                call = Expression.Call(cellP, m, moveP);
            }

            return Expression.Lambda<Func<Cell, Chara, PathManager.MoveType, bool>>(
                call, cellP, walkerP, moveP).Compile();
        }
    }
}
