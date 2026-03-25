using Board.Api.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Board.Api.Services
{
    public class AnnouncementService : IAnnouncementService
    {
        private readonly string _connectionString;

        // Отримуємо рядок підключення з appsettings.json
        public AnnouncementService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Announcement>> GetAllAsync(string category = null, string subCategory = null)
        {
            var announcements = new List<Announcement>();

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_GetAnnouncements", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Category", (object)category ?? DBNull.Value);
                    command.Parameters.AddWithValue("@SubCategory", (object)subCategory ?? DBNull.Value);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            announcements.Add(MapToAnnouncement(reader));
                        }
                    }
                }
            }
            return announcements;
        }

        public async Task<Announcement> GetByIdAsync(int id)
        {
            Announcement announcement = null;

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_GetAnnouncementById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Id", id);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            announcement = MapToAnnouncement(reader);
                        }
                    }
                }
            }
            return announcement;
        }

        public async Task<int> CreateAsync(Announcement announcement)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_CreateAnnouncement", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Title", announcement.Title);
                    command.Parameters.AddWithValue("@Description", announcement.Description);
                    command.Parameters.AddWithValue("@Status", announcement.Status);
                    command.Parameters.AddWithValue("@Category", announcement.Category);
                    command.Parameters.AddWithValue("@SubCategory", announcement.SubCategory);

                    await connection.OpenAsync();
                    var result = await command.ExecuteScalarAsync();
                    return Convert.ToInt32(result);
                }
            }
        }

        public async Task UpdateAsync(Announcement announcement)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_UpdateAnnouncement", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Id", announcement.Id);
                    command.Parameters.AddWithValue("@Title", announcement.Title);
                    command.Parameters.AddWithValue("@Description", announcement.Description);
                    command.Parameters.AddWithValue("@Status", announcement.Status);
                    command.Parameters.AddWithValue("@Category", announcement.Category);
                    command.Parameters.AddWithValue("@SubCategory", announcement.SubCategory);

                    await connection.OpenAsync();
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("sp_DeleteAnnouncement", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Id", id);

                    await connection.OpenAsync();
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        private Announcement MapToAnnouncement(SqlDataReader reader)
        {
            return new Announcement
            {
                Id = Convert.ToInt32(reader["Id"]),
                Title = reader["Title"].ToString(),
                Description = reader["Description"].ToString(),
                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                Status = Convert.ToBoolean(reader["Status"]),
                Category = reader["Category"].ToString(),
                SubCategory = reader["SubCategory"].ToString()
            };
        }
    }
}
