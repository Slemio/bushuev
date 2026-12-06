using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories
{
    public class AuthRepository(AppDbContext appDbContext, IMapper mapper) : IAuthRepository
    {
        public async Task<UserDto> AuthorizeUser(UserLoginDto userLoginDto)
        {
            var user = await appDbContext.Users
                .FirstOrDefaultAsync(u => u.Login == userLoginDto.Login);

            if(user == null)
            {
                throw new ArgumentException("Неверный логин или пароль");
            }

            if(!BCrypt.Net.BCrypt.Verify(userLoginDto.Password, user.PasswordHash))
            {
                throw new ArgumentException("Неверный логин или пароль");
            }

            return mapper.Map<UserDto>(user);
        }
    }
}
