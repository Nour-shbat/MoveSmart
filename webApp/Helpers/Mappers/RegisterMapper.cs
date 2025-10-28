 using DataAccess.DTO;
 using webApp.Models;

 namespace webApp.Helpers.Mappers
 {
     public static class RegisterMapper
     {
         public static RegisterDTO ToRegisterDTO(this LoginInputModel model)
         {
             return new RegisterDTO
             {
                 Email = model.Email,
                 Password = model.Password
             };
         }
     }
 }