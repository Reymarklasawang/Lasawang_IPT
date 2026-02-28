using Microsoft.Data.SqlClient;
using System;

namespace GarbageBinWPF.Framework.Parameters
{
    public static class GarbageDynamicParameters
    {
        public static SqlParameter[] Create(string name, string location)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@Name", name ?? string.Empty),
                new SqlParameter("@Location", location ?? string.Empty)
            };
        }

        [Obsolete("WithId is obsolete — include Id in your model or use an overload that accepts a full model. This method will be removed in a future release.")]
        public static SqlParameter[] WithId(int id)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@Id", id)
            };
        }
    }
}