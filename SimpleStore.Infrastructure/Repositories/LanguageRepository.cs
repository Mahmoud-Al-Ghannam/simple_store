using Microsoft.EntityFrameworkCore;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces.Respositories;
using SimpleStore.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Repositories {
    public class LanguageRepository : ILanguageRepository {

        private readonly ApplicationDbContext _dbContext;

        public LanguageRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }


        public async Task AddLanguageAsync(Language language) {
            language.LanguageId = 0;
            await _dbContext.AddAsync(language);
        }

        public async Task DeleteLanguageAsync(int languageId) {
            await _dbContext.Languages.Where(l => l.LanguageId == languageId).ExecuteDeleteAsync();
        }

        public async Task<bool> DoesLanguageExistByCodeAsync(string code) {
            return await _dbContext.Languages.AnyAsync(l => l.Code.ToLower() == code.ToLower());
        }

        public async Task<bool> DoesLanguageExistByIdAsync(int languageId) {
            return await _dbContext.Languages.AnyAsync(l => l.LanguageId == languageId);
        }

        public async Task<bool> DoesLanguageExistByNameAsync(string name) {
            return await _dbContext.Languages.AnyAsync(l => l.Name.ToLower() == name.ToLower());
        }

        public async Task<Language?> GetLanguageAsync(int languageId) {
            return await _dbContext.Languages.FirstOrDefaultAsync(l => l.LanguageId == languageId);
        }

        public async Task<Language?> GetLanguageByCodeAsync(string code) {
            return await _dbContext.Languages.FirstOrDefaultAsync(l => l.Code == code);
        }

        public async Task<IEnumerable<Language>> GetLanguagesAsync() {
            return await _dbContext.Languages.ToListAsync();
        }

        public Task UpdateLanguageAsync(Language language) {
            _dbContext.Languages.Update(language);
            return Task.CompletedTask;
        }
    }
}
