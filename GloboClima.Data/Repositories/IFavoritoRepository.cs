using Amazon.DynamoDBv2.DataModel;
using GloboClima.Domain.Interfaces;
using GloboClima.Domain.Models;

namespace GloboClima.Data.Repositories;

public interface IFavoritoRepository : IRepository<Favorito>;

public class FavoritoRepository(IDynamoDBContext db) : Repository<Favorito>(db), IFavoritoRepository;