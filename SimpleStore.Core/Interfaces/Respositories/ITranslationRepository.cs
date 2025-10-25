using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces.Respositories {
    public interface ITranslationRepository {
        public Task AddOrUpdateTranslationAsync(Translation translation);
        public Task AddOrUpdateTranslationDTOAsync<T>(T translationDTO, string entityType, int entityId) where T : TranslationDTO;
        public Task DeleteTranslationAsync(int translationId);
        public Task DeleteAllTranslationsForEntityAsync(string entityType, int entityId);
        public Task DeleteAllTranslationsForEntityTypeAsync(string entityType);
        public Task DeleteAllTranslationsForLanguageAsync(string languageCode);
        public Task UpdateTranslationAsync(Translation translation);
        public Task UpdateFieldNameAsync(string entityType,string oldFieldName,string newFieldName);
        public Task UpdateEntityTypeAsync(string oldEntityType, string newEntityType);
        public Task UpdateLanguageCodeAsync(string oldCode, string newCode);
        public Task<IEnumerable<Translation>> GetTranslationsAsync(int page, int limit, string? entityType, int? entityId, string? fieldName);
        public Task<Translation?> GetTranslationAsync(int translationId);
        public Task<Translation?> GetTranslationAsync(string languageCode, string entityType, int entityId, string fieldName);
        public Task<string?> GetFieldValueAsync(string languageCode, string entityType, int entityId, string fieldName);
        public Task<bool> DoesFieldValueExistsAsync(string? languageCode = null, string? entityType = null, string? fieldName = null, string? fieldValue = null, int? entityId = null);
        public Task<T?> GetTranslationForEntityAsync<T>(string entityType, string languageCode, int entityId) where T : TranslationDTO;
        public Task<IEnumerable<T>> GetTranslationsForEntityAsync<T>(string entityType, int entityId) where T : TranslationDTO;
    }
}
