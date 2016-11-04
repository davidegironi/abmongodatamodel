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
    public partial class GenericMongoDataRepository<T, M> : IGenericMongoDataRepository<T, M>
        where T : IGenericMongoEntity
        where M : class
    {
        /// <summary>
        /// OrderBy in ascending direction using a selector
        /// </summary>
        /// <returns></returns>
        public IGenericMongoOrder<T> OrderBy<TKey>(Expression<Func<T, TKey>> selector)
        {
            return new GenericMongoOrder<T, TKey>(this, selector, true);
        }

        /// <summary>
        /// OrderBy in descending direction using a selector
        /// </summary>
        /// <returns></returns>
        public IGenericMongoOrder<T> OrderByDescending<TKey>(Expression<Func<T, TKey>> selector)
        {
            return new GenericMongoOrder<T, TKey>(this, selector, false);
        }
    }
}
