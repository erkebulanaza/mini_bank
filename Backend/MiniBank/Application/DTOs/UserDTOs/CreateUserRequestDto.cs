namespace Application.DTOs.UserDTOs;

public class CreateUserRequestDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}