using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface IMovieService
    {
     Task<List<MovieEntity>> GetAll();
     Task<MovieEntity> Get(int MovieID);
     Task<bool> Delete(int MovieID);
     Task<bool> Update(MovieEntity UpdatedMove);
     Task<int> Add(MovieEntity NewMovie);
    }
}
