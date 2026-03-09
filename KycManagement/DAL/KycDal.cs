using KycManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace KycManagement.DAL
{
    public class KycDal
    {
        public int Insert(KycCreateDto dto)
        {
            try
            {
                using (SqlConnection con = Db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_Kyc_Insert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FullName", dto.FullName);
                    cmd.Parameters.AddWithValue("@FatherName", dto.FatherName);
                    cmd.Parameters.AddWithValue("@MobileNo", dto.MobileNo);
                    cmd.Parameters.AddWithValue("@Gender", dto.Gender);
                    cmd.Parameters.AddWithValue("@Address", dto.Address);
                    cmd.Parameters.AddWithValue("@ProofType", dto.ProofType);
                    cmd.Parameters.AddWithValue("@ProofNumber", dto.ProofNumber);

                    con.Open();
                    object result = cmd.ExecuteScalar();

                    int newId = 0;
                    int.TryParse(Convert.ToString(result), out newId);
                    return newId;
                }
            }
            catch (SqlException ex)
            {
                // UNIQUE index violation (duplicate)
                if (ex.Number == 2601 || ex.Number == 2627)
                    return -1;

                throw;
            }
        }
        public List<KycListDto> GetAll()
        {
            var list = new List<KycListDto>();

            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_Kyc_GetAll", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new KycListDto
                        {
                            KycId = Convert.ToInt32(dr["KycId"]),
                            FullName = Convert.ToString(dr["FullName"]),
                            FatherName = Convert.ToString(dr["FatherName"]),
                            MobileNo = Convert.ToString(dr["MobileNo"]),
                            Gender = Convert.ToString(dr["Gender"]),
                            Address = Convert.ToString(dr["Address"]),
                            ProofType = Convert.ToString(dr["ProofType"]),
                            ProofNumber = Convert.ToString(dr["ProofNumber"]),
                            Status = Convert.ToString(dr["Status"]),
                            CreatedDate = Convert.ToString(dr["CreatedDate"])
                        });
                    }
                }
            }

            return list;
        }

        public KycListDto GetById(int id)
        {
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_Kyc_GetById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@KycId", id);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;

                    return new KycListDto
                    {
                        KycId = Convert.ToInt32(dr["KycId"]),
                        FullName = Convert.ToString(dr["FullName"]),
                        FatherName = Convert.ToString(dr["FatherName"]),
                        MobileNo = Convert.ToString(dr["MobileNo"]),
                        Gender = Convert.ToString(dr["Gender"]),
                        Address = Convert.ToString(dr["Address"]),
                        ProofType = Convert.ToString(dr["ProofType"]),
                        ProofNumber = Convert.ToString(dr["ProofNumber"]),
                        Status = Convert.ToString(dr["Status"]),
                        CreatedDate = Convert.ToString(dr["CreatedDate"])
                    };
                }
            }
        }

        public int Update(KycListDto dto)
        {
            try
            {
                using (SqlConnection con = Db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_Kyc_Update", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@KycId", dto.KycId);
                    cmd.Parameters.AddWithValue("@FullName", dto.FullName);
                    cmd.Parameters.AddWithValue("@FatherName", dto.FatherName);
                    cmd.Parameters.AddWithValue("@MobileNo", dto.MobileNo);
                    cmd.Parameters.AddWithValue("@Gender", dto.Gender);
                    cmd.Parameters.AddWithValue("@Address", dto.Address);
                    cmd.Parameters.AddWithValue("@ProofType", dto.ProofType);
                    cmd.Parameters.AddWithValue("@ProofNumber", dto.ProofNumber);

                    con.Open();
                    object result = cmd.ExecuteScalar();

                    int rows = 0;
                    int.TryParse(Convert.ToString(result), out rows);
                    return rows; // 1 = updated, 0 = not found, -1 = duplicate
                }
            }
            catch (SqlException ex)
            {
                // Unique index violation safety
                if (ex.Number == 2601 || ex.Number == 2627)
                    return -1;

                throw;
            }
        }
        public int Approve(int id)
        {
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_Kyc_Approve", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@KycId", id);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(int id)
        {
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_Kyc_Delete", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@KycId", id);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}  