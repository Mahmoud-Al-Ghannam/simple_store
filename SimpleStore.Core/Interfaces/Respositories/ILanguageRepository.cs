using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces.Respositories {
    public interface ILanguageRepository {
        public Task AddLanguageAsync(Language language);
        public Task DeleteLanguageAsync(int languageId);
        public Task UpdateLanguageAsync(Language language);
        public Task<IEnumerable<Language>> GetLanguagesAsync();
        public Task<Language?> GetLanguageAsync(int languageId);
        public Task<Language?> GetLanguageByCodeAsync(string code);

        public Task<bool> DoesLanguageExistByIdAsync (int languageId);
        public Task<bool> DoesLanguageExistByCodeAsync (string code);
        public Task<bool> DoesLanguageExistByNameAsync (string name);
    }
}
