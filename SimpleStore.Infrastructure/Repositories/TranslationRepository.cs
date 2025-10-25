using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces.Respositories;
using SimpleStore.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Repositories {
    public class TranslationRepository : ITranslationRepository {

        private readonly ApplicationDbContext _dbContext;

        public TranslationRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task AddOrUpdateTranslationAsync(Translation translation) {
            translation.TranslationId = 0;
            var existingTranslation = await GetTranslationAsync(translation.LanguageCode, translation.EntityType, translation.EntityId, translation.FieldName);

            if (existingTranslation == null) {
                await _dbContext.AddAsync(translation);
            }
            else {
                translation.TranslationId = existingTranslation.TranslationId;
                await UpdateTranslationAsync(translation);
            }
        }

        public async Task AddOrUpdateTranslationDTOAsync<T>(T translationDTO, string entityType, int entityId) where T : TranslationDTO {
            Type type = typeof(T);
            foreach (var p in type.GetProperties()) {
                if (p.Name == nameof(TranslationDTO.LanguageCode)) continue;
                var translation = new Translation() {
                    EntityId = entityId,
                    EntityType = entityType,
                    FieldName = p.Name,
                    FieldValue = p.GetValue(translationDTO)?.ToString() ?? string.Empty,
                    LanguageCode = translationDTO.LanguageCode,
                };

                await AddOrUpdateTranslationAsync(translation);
            }
        }

        public async Task DeleteAllTranslationsForEntityAsync(string entityType, int entityId) {
            await _dbContext.Translations
                .Where(t => t.EntityType.ToLower() == entityType.ToLower() && t.EntityId == entityId)
                .ExecuteDeleteAsync();
        }

        public async Task DeleteAllTranslationsForEntityTypeAsync(string entityType) {
            await _dbContext.Translations
                .Where(t => t.EntityType.ToLower() == entityType.ToLower())
                .ExecuteDeleteAsync();
        }

        public async Task DeleteAllTranslationsForLanguageAsync(string languageCode) {
            await _dbContext.Translations
                .Where(t => t.LanguageCode.ToLower() == languageCode.ToLower())
                .ExecuteDeleteAsync();
        }

        public async Task DeleteTranslationAsync(int translationId) {
            await _dbContext.Translations.Where(t => t.TranslationId == translationId).ExecuteDeleteAsync();
        }

        public async Task<string?> GetFieldValueAsync(string languageCode, string entityType, int entityId, string fieldName) {
            return (await GetTranslationAsync(languageCode, entityType, entityId, fieldName))?.FieldValue;
        }

        public async Task<Translation?> GetTranslationAsync(int translationId) {
            return await _dbContext.Translations.FirstOrDefaultAsync(t => t.TranslationId == translationId);
        }

        public async Task<Translation?> GetTranslationAsync(string languageCode, string entityType, int entityId, string fieldName) {
            Translation? translation = await _dbContext.Translations
                .FirstOrDefaultAsync(t => t.EntityType.ToLower() == entityType.ToLower() &&
                    t.EntityId == entityId &&
                    t.FieldName.ToLower() == fieldName.ToLower() &&
                    t.LanguageCode.ToLower() == languageCode.ToLower());

            return translation;
        }

        public async Task<T?> GetTranslationForEntityAsync<T>(string entityType, string languageCode, int entityId) where T : TranslationDTO {
            Type type = typeof(T);
            var ob = Activator.CreateInstance(type);
            foreach (var p in type.GetProperties()) {
                if (p.Name == nameof(TranslationDTO.LanguageCode)) {
                    p.SetValue(ob, languageCode);
                }
                else {
                    string fieldName = p.Name;
                    string? fieldValue = await GetFieldValueAsync(languageCode, entityType, entityId, fieldName);
                    if (fieldValue == null) return null;
                    p.SetValue(ob, Convert.ChangeType(fieldValue, p.PropertyType));

                }
            }

            return (T?)ob;
        }

        public async Task<IEnumerable<T>> GetTranslationsForEntityAsync<T>(string entityType, int entityId) where T : TranslationDTO {
            List<T> translations = new List<T>();
            List<string> langCodes = await _dbContext.Languages.Select(l => l.Code).ToListAsync();
            foreach (var langCode in langCodes) {
                T? ob = await GetTranslationForEntityAsync<T>(entityType, langCode, entityId);
                if (ob != null) translations.Add(ob);
            }

            return translations;
        }


        public async Task<IEnumerable<Translation>> GetTranslationsAsync(int page, int limit, string? entityType, int? entityId, string? fieldName) {
            return await _dbContext.Translations
                .Where(t => (entityType == null || t.EntityType.ToLower() == entityType.ToLower()) &&
                            (entityId == null || t.EntityId == entityId) &&
                            (fieldName == null || t.FieldName.ToLower() == fieldName.ToLower())
                ).Skip((page - 1) * limit).Take(limit).ToListAsync();
        }

        public Task UpdateTranslationAsync(Translation translation) {
            _dbContext.Translations.Update(translation);
            return Task.CompletedTask;
        }

        public async Task UpdateFieldNameAsync(string entityType, string oldFieldName, string newFieldName) {
            var translations = await _dbContext.Translations
                .Where(t => t.EntityType.ToLower() == entityType.ToLower() &&
                        t.FieldName.ToLower() == oldFieldName.ToLower()
                ).ToListAsync();

            for (int i = 0; i < translations.Count; i++) {
                translations[i].FieldName = newFieldName;
                _dbContext.Update(translations[i]);
            }
        }

        public async Task UpdateEntityTypeAsync(string oldEntityType, string newEntityType) {
            var translations = await _dbContext.Translations
                .Where(t => t.EntityType.ToLower() == oldEntityType.ToLower()).ToListAsync();

            for (int i = 0; i < translations.Count; i++) {
                translations[i].EntityType = newEntityType;
                _dbContext.Update(translations[i]);
            }
        }

        public async Task UpdateLanguageCodeAsync(string oldCode, string newCode) {
            var translations = await _dbContext.Translations
                .Where(t => t.LanguageCode.ToLower() == oldCode.ToLower()).ToListAsync();

            for (int i = 0; i < translations.Count; i++) {
                translations[i].LanguageCode = newCode;
                _dbContext.Update(translations[i]);
            }
        }
        public async Task<bool> DoesFieldValueExistsAsync(string? languageCode = null, string? entityType = null, string? fieldName = null, string? fieldValue = null, int? entityId = null) {
            return await _dbContext.Translations
                .AnyAsync(t => (languageCode == null || t.LanguageCode.ToLower() == languageCode.ToLower()) &&
                    (entityType == null || t.EntityType.ToLower() == entityType.ToLower()) && 
                    (fieldName == null || t.FieldName.ToLower() == fieldName.ToLower()) &&
                    (fieldValue == null || t.FieldValue.ToLower() == fieldValue.ToLower()) &&
                    (entityId == null || t.EntityId == entityId)
            );
        }

    }
}
