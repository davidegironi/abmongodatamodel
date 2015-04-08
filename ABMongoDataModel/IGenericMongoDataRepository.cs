#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;
using System;
using System.Collections.Generic;

namespace AB.MongoData.Model
{
    public interface IGenericMongoDataRepository<T, M>
        where T : IGenericMongoEntity
        where M : class
    {
        IList<T> List(Func<T, bool> predicate);
        IList<T> List();
        T Find(string _id);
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
