using SQLite;
using TaskFlow.Models;

namespace TaskFlow.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "taskflow.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            // Crear tablas si no existen
            _database.CreateTableAsync<User>().Wait();
            _database.CreateTableAsync<TaskItem>().Wait();
        }

        // ==================== USUARIOS ====================

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _database.Table<User>()
                .Where(u => u.Email == email)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveUserAsync(User user)
        {
            if (user.Id != 0)
            {
                return await _database.UpdateAsync(user);
            }
            else
            {
                return await _database.InsertAsync(user);
            }
        }

        public async Task<bool> ValidateUserAsync(string email, string password)
        {
            var user = await GetUserByEmailAsync(email);
            return user != null && user.Password == password;
        }

        // ==================== TAREAS ====================

        public async Task<List<TaskItem>> GetTasksByUserAsync(int userId)
        {
            return await _database.Table<TaskItem>()
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<TaskItem> GetTaskByIdAsync(int id)
        {
            return await _database.Table<TaskItem>()
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveTaskAsync(TaskItem task)
        {
            if (task.Id != 0)
            {
                return await _database.UpdateAsync(task);
            }
            else
            {
                return await _database.InsertAsync(task);
            }
        }

        public async Task<int> DeleteTaskAsync(TaskItem task)
        {
            return await _database.DeleteAsync(task);
        }

        public async Task<int> ToggleTaskCompletedAsync(int taskId)
        {
            var task = await GetTaskByIdAsync(taskId);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                task.CompletedAt = task.IsCompleted ? DateTime.Now : null;
                return await _database.UpdateAsync(task);
            }
            return 0;
        }

        // ==================== ESTADÍSTICAS ====================

        public async Task<int> GetCompletedTasksCountAsync(int userId)
        {
            return await _database.Table<TaskItem>()
                .Where(t => t.UserId == userId && t.IsCompleted)
                .CountAsync();
        }

        public async Task<int> GetPendingTasksCountAsync(int userId)
        {
            return await _database.Table<TaskItem>()
                .Where(t => t.UserId == userId && !t.IsCompleted)
                .CountAsync();
        }
    }
}
