using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions.Route
{
    public static class RouteActionFactory
    {
        public static IRouteAction Create<T>(Vector3[] nodes, bool reverse)
        {
            var type = typeof(T);

            switch (type)
            {
                case Type _ when type == typeof(RouteAction) :
                    return new RouteAction(nodes, reverse);
                default:
                    throw new NotSupportedException($"IRouteAction does not support this type {typeof(T)}");
            }
        }

        public static IRouteAction Clone<T>(this IRouteAction source, bool reverse)
        {
            var result = Create<T>(source.GetNodes(), reverse);
            result.Reset();

            return result;
        }
    }
}