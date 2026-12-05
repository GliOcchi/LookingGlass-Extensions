using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace LookingGlassExtensions
{
    // Cache accessors, not values: live balance changes are visible on the next read.
    internal sealed class LiveNumberFields
    {
        private readonly Type type;
        private readonly Dictionary<string,Func<double>> getters = new Dictionary<string,Func<double>>(StringComparer.Ordinal);
        internal readonly Func<string,double> Read;
        internal LiveNumberFields(Type type) { this.type=type; Read=Get; }
        private double Get(string name)
        {
            if (!getters.TryGetValue(name,out var getter))
            {
                var field=type?.GetField(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static);
                if(field==null) throw new MissingFieldException(type?.FullName,name);
                getter=Expression.Lambda<Func<double>>(Expression.Convert(Expression.Field(null,field),typeof(double))).Compile();
                getters.Add(name,getter);
            }
            return getter();
        }
    }
}
