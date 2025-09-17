using MyRecipeBook.Communication;

namespace MyRecipeBook.API.UseCases.User.Register
{
    public class RegisterUserUseCase
    {
        public ResponseRegisterUserJson Execute(RequestRegisterUserJson request)
        {
            var validator = new RegisterUserValidator();
            var result = validator.Validate(request);

            if (result.IsValid == false)
            {
                var errorMessages = result.Errors.Select(e => e.ErrorMessage);
                throw new ArgumentException();
            }

            return new ResponseRegisterUserJson
            {
                Name = request.Name,
            };
        }
    }
}
