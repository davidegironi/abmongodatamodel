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
        IList<T> List(IMongoQuery query);
        IList<T> List(IMongoQuery query, ref string exceptionTrace);
        IList<T> List(Expression<Func<T, bool>> predicate);
        IList<T> List(Expression<Func<T, bool>> predicate, ref string exceptionTrace);
        IList<T> List();
        IList<T> List(ref string exceptionTrace);
        T Find(string _id);
        T Find(string _id, ref string exceptionTrace);
        long Count(IMongoQuery query);
        long Count(IMongoQuery query, ref string exceptionTrace);
        long Count(Expression<Func<T, bool>> predicate);
        long Count(Expression<Func<T, bool>> predicate, ref string exceptionTrace);
        long Count();
        long Count(ref string exceptionTrace);
        T FindOne(IMongoQuery query);
        T FindOne(IMongoQuery query, ref string exceptionTrace);
        T FindOne(Expression<Func<T, bool>> predicate);
        T FindOne(Expression<Func<T, bool>> predicate, ref string exceptionTrace);
        T FindOne();
        T FindOne(ref string exceptionTrace);
        bool Any(IMongoQuery query);
        bool Any(IMongoQuery query, ref string exceptionTrace);
        bool Any(Expression<Func<T, bool>> predicate);
        bool Any(Expression<Func<T, bool>> predicate, ref string exceptionTrace);
        bool Any();
        bool Any(ref string exceptionTrace);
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
        bool CanRemove(bool checkForeingKeys, ref string[] errors, T item);
        bool CanRemove(bool checkForeingKeys, T item);
        bool CanRemove(ref string[] errors, T item);
        bool CanRemove(T items);
    }
}
