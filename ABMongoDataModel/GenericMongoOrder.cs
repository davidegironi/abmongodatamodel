#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq;
using System.Linq.Expressions;

namespace AB.MongoData.Model
{
    public class GenericMongoOrder<T> : IGenericMongoOrder<T>
        where T : IGenericMongoEntity
    {
        /// <summary>
        /// Sorting directions
        /// </summary>
        public enum Sort { Ascending, Descending };

        /// <summary>
        /// Sorting direction
        /// </summary>
        public Sort Direction { get; private set; }

        /// <summary>
        /// Entity selector
        /// </summary>
        public Expression<Func<T, object>> Selector { get; private set; }

        /// <summary>
        /// Caller
        /// </summary>
        private object _caller = null;

        /// <summary>
        /// Order constructor
        /// </summary>
        /// <param name="caller"></param>
        public GenericMongoOrder(object caller)
        {
            _caller = caller;
            Direction = Sort.Ascending;
            Selector = null;
        }

        /// <summary>
        /// Order constructor that sets the direction and the selector
        /// </summary>
        /// <param name="caller"></param>
        /// <param name="selector"></param>
        /// <param name="direction"></param>
        public GenericMongoOrder(object caller, Expression<Func<T, object>> selector, Sort direction)
        {
            _caller = caller;
            Direction = direction;
            Selector = selector;
        }

        /// <summary>
        /// Get the parent GenericDataOrder
        /// </summary>
        public GenericMongoOrder<T> Parent
        {
            get
            {
                if (_caller.GetType() == typeof(GenericMongoOrder<T>))
                    return (GenericMongoOrder<T>)_caller;
                else
                    return null;
            }
        }

        /// <summary>
        /// Check if has a GenericDataOrder parent
        /// </summary>
        /// <returns></returns>
        public bool HasParent()
        {
            if (_caller.GetType() != typeof(GenericMongoOrder<T>))
                return false;
            return true;
        }

        /// <summary>
        /// Ascending order
        /// </summary>
        /// <param name="selector"></param>
        /// <returns></returns>
        public IGenericMongoOrder<T> ThenBy(Expression<Func<T, object>> selector)
        {
            return new GenericMongoOrder<T>(this, selector, GenericMongoOrder<T>.Sort.Ascending);
        }

        /// <summary>
        /// Descending order
        /// </summary>
        /// <param name="selector"></param>
        /// <returns></returns>
        public IGenericMongoOrder<T> ThenByDescending(Expression<Func<T, object>> selector)
        {
            return new GenericMongoOrder<T>(this, selector, GenericMongoOrder<T>.Sort.Descending);
        }

        /// <summary>
        /// Build the reversed array that can be used to evaluate ordered selectors
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static GenericMongoOrder<T>[] ToArray(GenericMongoOrder<T> order)
        {
            GenericMongoOrder<T>[] ret = new GenericMongoOrder<T>[] { };
            GenericMongoOrder<T> currentOrder = order;
            while (currentOrder != null)
            {
                ret = ret.Concat(new GenericMongoOrder<T>[] { new GenericMongoOrder<T>(null, currentOrder.Selector, currentOrder.Direction) }).ToArray();
                if (currentOrder.HasParent())
                    currentOrder = currentOrder.Parent;
                else
                    currentOrder = null;
            }
            return ret.Reverse().ToArray();
        }
    }
}