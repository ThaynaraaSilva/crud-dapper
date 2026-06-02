using Crud.Models;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Data;

namespace Crud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoasApiController : ControllerBase
    {
        private readonly string ConnectionString =
        "User ID=postgres;Password=maria2026;Host=localhost;Port=5432;Database=DBPessoas;";

        [HttpGet]
        public IActionResult Get()
        {
            using IDbConnection con = new NpgsqlConnection(ConnectionString);

            string sql = "SELECT * FROM pessoas";

            var pessoas = con.Query<Pessoas>(sql);

            return Ok(pessoas);
        }

        [HttpPost]
        public IActionResult Post(Pessoas pessoa)
        {
            using IDbConnection con = new NpgsqlConnection(ConnectionString);

            string sql =
            "INSERT INTO pessoas(nome,idade,peso) VALUES(@Nome,@Idade,@Peso)";

            con.Execute(sql, pessoa);

            return Ok("Pessoa cadastrada");
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Pessoas pessoa)
        {
            using IDbConnection con = new NpgsqlConnection(ConnectionString);

            string sql =
            @"UPDATE pessoas
              SET nome=@Nome,
                  idade=@Idade,
                  peso=@Peso
              WHERE pessoaid=@PessoaId";

            pessoa.PessoaId = id;

            con.Execute(sql, pessoa);

            return Ok("Pessoa atualizada");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using IDbConnection con = new NpgsqlConnection(ConnectionString);

            string sql =
            "DELETE FROM pessoas WHERE pessoaid=@id";

            con.Execute(sql, new { id });

            return Ok("Pessoa removida");
        }
    }
}