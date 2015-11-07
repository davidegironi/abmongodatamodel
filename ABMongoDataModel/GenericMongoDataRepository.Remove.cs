#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;
using MongoDB.Driver.Builders;
using System;

namespace AB.MongoData.Model
{
    public partial class GenericMongoDataRepository<T, M> : IGenericMongoDataRepository<T, M>
        where T : IGenericMongoEntity
        where M : class
    {
        /// <summary>
        /// Remove an item
        /// </summary>
        /// <param name="item"></param>
        public virtual void Remove(T item)
        {
            //remove items
            Collection.Remove(Query<T>.EQ<ObjectId>(p => p._id, item._id));
        }

        /// <summary>
        /// Remove an item, do check actions, return error messages, if any exception raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Remove(ref string[] errors, ref string exceptionTrace, T item)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be removed
                if (CanRemove(ref errors, item))
                {
                    try
                    {
                        //try to remove item
                        Remove(item);
                        ret = true;
                    }
                    catch (Exception ex)
                    {
                        //build string for exception raised during context commit
                        try
                        {
                            GetExceptionString(ref exceptionTrace, 0, ex);
                        }
                        catch
                        {
                            exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //build string for exception raised during check actions
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }
    }
}
