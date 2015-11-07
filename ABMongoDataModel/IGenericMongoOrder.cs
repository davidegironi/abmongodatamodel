#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq.Expressions;

namespace AB.MongoData.Model
{
    public interface IGenericMongoOrder<T>
        where T : IGenericMongoEntity
    {
        IGenericMongoOrder<T> ThenBy(Expression<Func<T, object>> selector);
        IGenericMongoOrder<T> ThenByDescending(Expression<Func<T, object>> selector);
    }
}
