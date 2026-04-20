using BankApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankApp.BankDAL
{
    public class GroupRepository
    {
        private readonly DatabaseHelper _db;

        public GroupRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Group> GetAll()
        {
            var groups = new List<Group>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT g.*, e.Name as SMName,
                       (SELECT COUNT(*) FROM GroupMembers gm WHERE gm.GroupId = g.GroupId) as MemberCount
                FROM Groups g
                LEFT JOIN Employees e ON g.SMEmpId = e.EmployeeId
                ORDER BY g.CreatedAt DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var group = MapToGroup(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("SMName")))
                {
                    group.SMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("SMName")) };
                }
                groups.Add(group);
            }
            return groups;
        }

        public Group? GetById(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT g.*, e.Name as SMName
                FROM Groups g
                LEFT JOIN Employees e ON g.SMEmpId = e.EmployeeId
                WHERE g.GroupId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var group = MapToGroup(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("SMName")))
                {
                    group.SMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("SMName")) };
                }
                return group;
            }
            return null;
        }

        public List<Group> GetBySM(int smEmpId)
        {
            var groups = new List<Group>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("SELECT * FROM Groups WHERE SMEmpId = @SMEmpId ORDER BY CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@SMEmpId", smEmpId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                groups.Add(MapToGroup(reader));
            }
            return groups;
        }

        public void Create(Group group)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                INSERT INTO Groups (GroupName, GroupCode, Village, SMEmpId, Status, CreatedAt, UpdatedAt)
                VALUES (@GroupName, @GroupCode, @Village, @SMEmpId, @Status, @CreatedAt, @UpdatedAt)",
                connection);

            command.Parameters.AddWithValue("@GroupName", group.GroupName);
            command.Parameters.AddWithValue("@GroupCode", group.GroupCode);
            command.Parameters.AddWithValue("@Village", group.Village);
            command.Parameters.AddWithValue("@SMEmpId", group.SMEmpId);
            command.Parameters.AddWithValue("@Status", group.Status);
            command.Parameters.AddWithValue("@CreatedAt", group.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", group.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Update(Group group)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Groups SET
                    GroupName = @GroupName,
                    GroupCode = @GroupCode,
                    Village = @Village,
                    SMEmpId = @SMEmpId,
                    Status = @Status,
                    UpdatedAt = @UpdatedAt
                WHERE GroupId = @GroupId",
                connection);

            command.Parameters.AddWithValue("@GroupId", group.GroupId);
            command.Parameters.AddWithValue("@GroupName", group.GroupName);
            command.Parameters.AddWithValue("@GroupCode", group.GroupCode);
            command.Parameters.AddWithValue("@Village", group.Village);
            command.Parameters.AddWithValue("@SMEmpId", group.SMEmpId);
            command.Parameters.AddWithValue("@Status", group.Status);
            command.Parameters.AddWithValue("@UpdatedAt", group.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("DELETE FROM Groups WHERE GroupId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<GroupMember> GetGroupMembers(int groupId)
        {
            var members = new List<GroupMember>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT gm.*, t.Name as TargetName
                FROM GroupMembers gm
                LEFT JOIN Targets t ON gm.TargetId = t.TargetId
                WHERE gm.GroupId = @GroupId
                ORDER BY gm.JoinedAt", connection);
            command.Parameters.AddWithValue("@GroupId", groupId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var member = new GroupMember
                {
                    GroupMemberId = reader.GetInt32(reader.GetOrdinal("GroupMemberId")),
                    GroupId = reader.GetInt32(reader.GetOrdinal("GroupId")),
                    TargetId = reader.GetInt32(reader.GetOrdinal("TargetId")),
                    IsLeader = reader.GetBoolean(reader.GetOrdinal("IsLeader")),
                    JoinedAt = reader.GetDateTime(reader.GetOrdinal("JoinedAt"))
                };

                if (!reader.IsDBNull(reader.GetOrdinal("TargetName")))
                {
                    member.Target = new Target { Name = reader.GetString(reader.GetOrdinal("TargetName")) };
                }

                members.Add(member);
            }
            return members;
        }

        public void AddGroupMember(GroupMember member)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                INSERT INTO GroupMembers (GroupId, TargetId, IsLeader, JoinedAt)
                VALUES (@GroupId, @TargetId, @IsLeader, @JoinedAt)",
                connection);

            command.Parameters.AddWithValue("@GroupId", member.GroupId);
            command.Parameters.AddWithValue("@TargetId", member.TargetId);
            command.Parameters.AddWithValue("@IsLeader", member.IsLeader);
            command.Parameters.AddWithValue("@JoinedAt", member.JoinedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void RemoveGroupMember(int groupMemberId)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("DELETE FROM GroupMembers WHERE GroupMemberId = @Id", connection);
            command.Parameters.AddWithValue("@Id", groupMemberId);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<string> GetVillages()
        {
            var villages = new List<string>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("SELECT DISTINCT Village FROM Groups ORDER BY Village", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                villages.Add(reader.GetString(reader.GetOrdinal("Village")));
            }
            return villages;
        }

        private Group MapToGroup(SqlDataReader reader)
        {
            return new Group
            {
                GroupId = reader.GetInt32(reader.GetOrdinal("GroupId")),
                GroupName = reader.GetString(reader.GetOrdinal("GroupName")),
                GroupCode = reader.GetString(reader.GetOrdinal("GroupCode")),
                Village = reader.GetString(reader.GetOrdinal("Village")),
                SMEmpId = reader.GetInt32(reader.GetOrdinal("SMEmpId")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}
