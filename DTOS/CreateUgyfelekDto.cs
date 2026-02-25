using System.ComponentModel.DataAnnotations;
namespace GameStore.DTOS;

public record class CreateUgyfelekDto
(
    int id_ugyfelek,
[Required][StringLength(50)] string nev , 
[Required] string teloszam 
);
