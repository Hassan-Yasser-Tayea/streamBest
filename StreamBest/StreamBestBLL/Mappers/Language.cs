using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.DTOs;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Mappers
{
    public static class LanguageMapper
    {
        public static List<LanguageDTO> ToDTO(List<LanguageEntity> languages)
        {
            List<LanguageDTO> languageDTOs = new List<LanguageDTO>();

            foreach (LanguageEntity language in languages)
            {
                var languageDTO = new LanguageDTO()
                {
                    LanguageID = language.LanguageID,
                    LanguageName = language.LangaugeName
                };
                languageDTOs.Add(languageDTO);
            }
            return languageDTOs;
        }

    }
}
