#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace AB.MongoData.Model
{
    public interface IGenericMongoDataRepository<T, M>
        where T : IGenericMongoEntity
        where M : class
    {
        IList<T> List(FilterDefinition<T> query);
        IList<T> List(FilterDefinition<T> query, ref string exceptionTrace);
        IList<T> List(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby, Nullable<int> skip, Nullable<int> take);
        IList<T> List(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby, Nullable<int> skip, Nullable<int> take, ref string exceptionTrace);
        IList<T> List(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby);
        IList<T> List(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby, ref string exceptionTrace);
        IList<T> List(IGenericMongoOrder<T> orderby);
        IList<T> List(IGenericMongoOrder<T> orderby, ref string exceptionTrace);
        IList<T> List(Expression<Func<T, bool>> predicate);
        IList<T> List(Expression<Func<T, bool>> predicate, ref string exceptionTrace);
        IList<T> List();
        IList<T> List(ref string exceptionTrace);
        void Add(T item);
        bool Add(ref string[] errors, ref string exceptionTrace, T item);
        void Update(T item);
        bool Update(ref string[] errors, ref string stringexceptionTrace, T item);
        void Remove(T item);
        bool Remove(ref string[] errors, ref string exceptionTrace, T item);
        bool CanAdd(ref string[] errors, T item);
        bool CanAdd(T items);
        bool CanUpdate(ref string[] errors, T item);
        bool CanUpdate(T item);
        bool CanRemove(ref string[] errors, T item);
        bool CanRemove(T items);
        IGenericMongoOrder<T> OrderBy<TKey>(Expression<Func<T, TKey>> selector);
        IGenericMongoOrder<T> OrderByDescending<TKey>(Expression<Func<T, TKey>> selector);
        T Find(string _id);
        T Find(string _id, ref string exceptionTrace);
        T FindOne(FilterDefinition<T> query);
        T FindOne(FilterDefinition<T> query, ref string exceptionTrace);
        T FindOne(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby);
        T FindOne(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby, ref string exceptionTrace);
        T FindOne(IGenericMongoOrder<T> orderby);
        T FindOne(IGenericMongoOrder<T> orderby, ref string exceptionTrace);
        T FindOne(Expression<Func<T, bool>> predicate);
        T FindOne(Expression<Func<T, bool>> predicate, ref string exceptionTrace);
        T FindOne();
        T FindOne(ref string exceptionTrace);
        long Count(FilterDefinition<T> query);
        long Count(FilterDefinition<T> query, ref string exceptionTrace);
        long Count(Expression<Func<T, bool>> predicate);
        long Count(Expression<Func<T, bool>> predicate, ref string exceptionTrace);
        long Count();
        long Count(ref string exceptionTrace);
        bool Any(FilterDefinition<T> query);
        bool Any(FilterDefinition<T> query, ref string exceptionTrace);
        bool Any(Expression<Func<T, bool>> predicate);
        bool Any(Expression<Func<T, bool>> predicate, ref string exceptionTrace);
        bool Any();
        bool Any(ref string exceptionTrace);
    }
}
