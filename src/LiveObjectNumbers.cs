using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace LookingGlassExtensions
{
    // Cache field/property accessors, not values: runtime configuration remains authoritative.
    internal sealed class LiveObjectNumbers
    {
        private readonly object instance;
        private readonly Type type;
        private readonly Dictionary<string,Func<double>> getters=new Dictionary<string,Func<double>>(StringComparer.Ordinal);
        internal readonly Func<string,double> Read;
        internal LiveObjectNumbers(Type type,object instance=null){this.type=type;this.instance=instance;Read=Get;}
        private double Get(string path)
        {
            if(!getters.TryGetValue(path,out var getter))
            {
                Expression value=null;Type owner=type;string members=path;
                int separator=path.IndexOf("::",StringComparison.Ordinal);
                if(separator>=0){owner=type.Assembly.GetType(path.Substring(0,separator),true);members=path.Substring(separator+2);}
                foreach(string segment in members.Split('.'))
                {
                    var field=owner.GetField(segment,BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.FlattenHierarchy);
                    if(field!=null)value=field.IsLiteral?Expression.Constant(field.GetRawConstantValue(),field.FieldType):Expression.Field(field.IsStatic?null:value??Expression.Constant(instance,type),field);
                    else
                    {
                        var property=owner.GetProperty(segment,BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.FlattenHierarchy);
                        if(property==null)throw new MissingMemberException(owner.FullName,segment);
                        value=Expression.Property(property.GetMethod.IsStatic?null:value??Expression.Constant(instance,type),property);
                    }
                    owner=value.Type;
                }
                if(!owner.IsPrimitive && owner.GetProperty("Value") is PropertyInfo entryValue){value=Expression.Property(value,entryValue);owner=value.Type;}
                if(owner==typeof(bool))value=Expression.Condition(value,Expression.Constant(1d),Expression.Constant(0d));
                else value=Expression.Convert(value,typeof(double));
                getter=Expression.Lambda<Func<double>>(value).Compile();getters.Add(path,getter);
            }
            return getter();
        }
    }
    internal struct ContentState
    {
        internal bool Available,TeamCountKnown,HasAmount;
        internal double Level,HealthFraction;
        internal double Amount;
        internal int TeamCount;
        internal Func<string,int> Buff;
        internal int Count(string name)=>Available && Buff!=null?Buff(name):0;
    }
}
