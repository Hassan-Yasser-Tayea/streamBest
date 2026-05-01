using StreamBestApi.Models;
using StreamBestBLL.DTOs;

namespace StreamBestApi.Mappers
{
    public static class LanguageMapper
    {
        public static List<LanguageModel> ToModel(List<LanguageDTO> languageDTOs)
        {
            List<LanguageModel> languageModels = new List<LanguageModel>();

            foreach (LanguageDTO languageDTO in languageDTOs)
            {
                LanguageModel languageModel = new LanguageModel()
                {
                    LanguageId = languageDTO.LanguageID,
                    LanguageName = languageDTO.LanguageName
                };
                languageModels.Add(languageModel);
            }
            return languageModels;
        }
    }
}