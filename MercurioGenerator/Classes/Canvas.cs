using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Configuration;
using Newtonsoft.Json;
using System.Threading.Tasks;
using MercurioGenerator.Classes;

namespace Classes.Canvas
{
    public class Canvas
    {
        private readonly string HostName;

        public Canvas(string hostName, string token)
        {
            HostName = hostName;
            HttpClientFactory.GetClient().DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public ContentMigration.ContentMigration EnviarCopia(string cursoOrigen, string cursoDestino)
        {
            ContentMigration.ContentMigration contentMigration = SendContentMigration(cursoOrigen, cursoDestino).Result;
            return contentMigration;
        }

        private async Task<ContentMigration.ContentMigration> SendContentMigration(string cursoOrigen, string cursoDestino)
        {
            try
            {
                string copiasPath = BuildHelper.BuildCopiasPath(cursoOrigen, cursoDestino);

                Uri uri = UriHelper.BuildEndpointUri(HostName, copiasPath, "");
                HttpResponseMessage response = await HttpClientFactory.GetClient().PostAsync(uri, null).ConfigureAwait(false);

                string contenido = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return JsonHelper.Deserialize<ContentMigration.ContentMigration>(contenido);
                }
                else
                {
                    var errors = JsonHelper.Deserialize<Errors.Errors>(contenido);
                    if (errors?.errors?.Length > 0)
                    {
                        StringBuilder erroresBuilder = new StringBuilder();
                        foreach (Errors.Error error in errors.errors)
                        {
                            erroresBuilder.Append(error.message).Append("|");
                        }

                        throw new ArgumentException(
                            erroresBuilder.ToString().TrimEnd('|'), nameof(cursoOrigen));
                    }

                    throw new ArgumentException(errors?.message ?? "Error desconocido al procesar la respuesta.");
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,
                    $"Error al copiar el contenido de {cursoOrigen} a {cursoDestino} en Canvas",
                    "SendContentMigration",
                    ex
                );

                return new ContentMigration.ContentMigration();
            }
        }

        public string GetPlantilla(string sis_course_id)
        {
            BlueprintSubscription.BlueprintSubscription[] platillas = GetBlueprintSubscription(sis_course_id).Result;
            if ((platillas != null) && (platillas.Length > 0))
                return platillas[0].blueprint_course.sis_course_id;
            else
                return "";
        }

        private static void ManejoErrores(string contenido)
        {
            Errors.Errors errors = JsonHelper.Deserialize<Errors.Errors>(contenido);
            if ((errors.errors != null) && (errors.errors.Length > 0))
            {
                StringBuilder erroresBuilder = new StringBuilder();
                foreach (Errors.Error error in errors.errors)
                {
                    erroresBuilder.Append(error.message + "|");
                }
                throw new ArgumentException(erroresBuilder.ToString().Substring(0, erroresBuilder.Length - 1));
            }
            else
                throw new ArgumentException(errors.message);
        }

        private async Task<BlueprintSubscription.BlueprintSubscription[]> GetBlueprintSubscription(string sis_course_id)
        {
            BlueprintSubscription.BlueprintSubscription[] plantillas = null;
            try
            {
                Uri uri = new Uri($"{HostName}{ConfigurationManager.AppSettings["BlueprintSubscriptionsPath"].Replace(Configuracions.Configuracions.CourseId, sis_course_id + sis_course_id)}");

                HttpResponseMessage response = await HttpClientFactory.GetClient().GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    plantillas = JsonHelper.Deserialize<BlueprintSubscription.BlueprintSubscription[]>(contenido);
                }
                else
                {
                    ManejoErrores(await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Errors.Error al leer la plantilla del curso {sis_course_id} en Canvas", "GetBlueprintSubscription", ex);
            }
            return plantillas;
        }

        public CourseCanvas.CourseCanvas GetCurso(string sis_course_id)
        {
            CourseCanvas.CourseCanvas curso = GetCourse(sis_course_id).Result;
            return curso;
        }

        private async Task<CourseCanvas.CourseCanvas> GetCourse(string sis_course_id)
        {
            CourseCanvas.CourseCanvas course = new CourseCanvas.CourseCanvas();
            try
            {
                Uri uri = new Uri($"{HostName}{ConfigurationManager.AppSettings["CourseGetPath"].Replace(":id", sis_course_id + sis_course_id)}");

                HttpResponseMessage response = await HttpClientFactory.GetClient().GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    course = JsonHelper.Deserialize<CourseCanvas.CourseCanvas>(contenido);
                }
                else
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    Errors.Errors errors = JsonHelper.Deserialize<Errors.Errors>(contenido);
                    if ((errors.errors != null) && (errors.errors.Length > 0))
                    {
                        StringBuilder erroresBuilder = new StringBuilder();
                        foreach (Errors.Error error in errors.errors)
                        {
                            erroresBuilder.Append(error.message + "|");
                        }
                        if (erroresBuilder.ToString().Substring(0, erroresBuilder.Length - 1) != "The specified resource does not exist.")
                            throw new ArgumentException(erroresBuilder.ToString().Substring(0, erroresBuilder.Length - 1));
                    }
                    else
                        throw new ArgumentException(errors.message);
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Errors.Error al leer el curso {sis_course_id} en Canvas", "GetCourse", ex);
            }
            return course;
        }

        public async Task<string> GetUserIDAsync(string username, string sis_user_id)
        {
            UserCanvas.UserCanvas user = await GetUserAsync(username, sis_user_id).ConfigureAwait(false);
            return user?.sis_user_id ?? string.Empty;
        }

        public async Task<UserCanvas.UserCanvas> GetUsuarioAsync(string username, string sis_user_id)
        {
            return await GetUserAsync(username, sis_user_id).ConfigureAwait(false) ?? new UserCanvas.UserCanvas();
        }

        public async Task<bool> CheckUsernameExisteAsync(string username)
        {
            return await GetUser(username).ConfigureAwait(false) != null;
        }

        private async Task<UserCanvas.UserCanvas> GetUserAsync(string username, string sis_user_id)
        {
            UserCanvas.UserCanvas user = null;
            try
            {
                string userId = !string.IsNullOrWhiteSpace(username) ? username : sis_user_id;
                string idType = !string.IsNullOrWhiteSpace(username) ? "login" : "user";
                string userIdentifier = $"sis_{idType}_id:{userId}";

                string content = await GetUserContentAsync(userIdentifier).ConfigureAwait(false);
                user = JsonHelper.Deserialize<UserCanvas.UserCanvas>(content);
            }
            catch (Exception ex)
            {
                string userId = !string.IsNullOrWhiteSpace(username) ? username : sis_user_id;
                LogHelper.LogError(
                    string.Empty,
                    string.Empty,
                    $"Error al leer el usuario {userId} en Canvas",
                    nameof(GetUserAsync),
                    ex
                );
            }
            return user;
        }

        private async Task<string> GetUserContentAsync(string userIdentifier)
        {
            string userPath = GeneralHelper.BuildUserPath(userIdentifier);
            Uri uri = new Uri($"{HostName}{userPath}");

            HttpResponseMessage response = await GeneralHelper.SendHttpRequestAsync(HttpClientFactory.GetClient(), uri).ConfigureAwait(false);

            return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        }

        private async Task<UserCanvas.UserCanvas> GetUser(string username)
        {
            try
            {
                string userPathCanvas = GeneralHelper.BuildUserPathCanvas(username);
                string url = $"{HostName}{userPathCanvas}";
                return await GeneralHelper.FetchFromApiAsync<UserCanvas.UserCanvas>(url).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty, $"Error al leer el usuario {username} en Canvas", "GetUser", ex);
                return null;
            }
        }

        public Login.Login SaveLogin(string user_id, string login_id, string sis_user_id, string integration_id)
        {
            Login.Login login = PostLogin(user_id, login_id, sis_user_id, integration_id).Result;
            return login;
        }

        private async Task<Login.Login> PostLogin(string user_id, string login_id, string sis_user_id, string integration_id)
        {

            try
            {
                string loginPath = $"{ConfigurationManager.AppSettings["LoginPath"]}?user[id]=:user_id&login[unique_id]=:login_id&login[sis_user_id]=:sis_user_id&login[integration_id]=:integration_id";

                Uri uri = new Uri($"{HostName}{loginPath.Replace(Configuracions.Configuracions.UserId, user_id).Replace(":login_id", login_id).Replace(":sis_user_id", sis_user_id).Replace(":integration_id", integration_id)}");

                HttpResponseMessage response = await HttpClientFactory.GetClient().PostAsync(uri, null).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    Login.Login login = JsonHelper.Deserialize<Login.Login>(contenido);
                    return login;
                }
                else
                {
                    ManejoErrores(await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Errors.Error al agregar el login {login_id} al usuario {user_id} en Canvas", "PostLogin", ex);
                return new Login.Login();
            }
            return new Login.Login();
        }

        public Resultado.Resultado DesasociarBlueprint(string course_id, string blueprint_id)
        {
            Resultado.Resultado resultado = PutAssociatedAndDissociatedCourse(course_id, blueprint_id, "dissociatedCoursePath").Result;
            return resultado;
        }

        private async Task<Resultado.Resultado> PutAssociatedAndDissociatedCourse(string course_id, string blueprint_id, string tipo)
        {

            try
            {
                string tipoConfig = tipo == "associated" ? ConfigurationManager.AppSettings["AssociatedCoursePath"] : ConfigurationManager.AppSettings["DissociatedCoursePath"];
                Uri uri = new Uri($"{HostName}{tipoConfig.Replace(":blueprint_id", Configuracions.Configuracions.SisCourseId + blueprint_id).Replace(Configuracions.Configuracions.CourseId, course_id)}");

                HttpResponseMessage response = await HttpClientFactory.GetClient().PutAsync(uri, null).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    Resultado.Resultado resultado = JsonHelper.Deserialize<Resultado.Resultado>(contenido);
                    return resultado;
                }
                else
                {
                    ManejoErrores(await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                if (tipo == "associated")
                    LogHelper.LogError(string.Empty, string.Empty, $"Errors.Error al asociar el template {blueprint_id} al curso {course_id} en Canvas", "PutAssociatedCourse", ex);
                else
                    LogHelper.LogError(string.Empty, string.Empty, $"Errors.Error al desasociar el template {blueprint_id} al curso {course_id} en Canvas", "PutDissociatedCourse", ex);

                return new Resultado.Resultado();
            }
            return new Resultado.Resultado();
        }

        public Resultado.Resultado AsociarBlueprint(string course_id, string blueprint_id)
        {
            Resultado.Resultado resultado = PutAssociatedAndDissociatedCourse(course_id, blueprint_id, "associated").Result;
            return resultado;
        }


        public BlueprintMigration.BlueprintMigration EjecutarBlueprint(string blueprint_id)
        {
            BlueprintMigration.BlueprintMigration blueprintMigration = PostMigrationAssociatedCourse(blueprint_id).Result;
            return blueprintMigration;
        }

        private async Task<BlueprintMigration.BlueprintMigration> PostMigrationAssociatedCourse(string blueprint_id)
        {

            try
            {
                Uri uri = new Uri($"{HostName}{ConfigurationManager.AppSettings["MigrationAssociatedCoursePath"].Replace(":blueprint_id", Configuracions.Configuracions.SisCourseId + blueprint_id)}");

                HttpResponseMessage response = await HttpClientFactory.GetClient().PostAsync(uri, null).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    BlueprintMigration.BlueprintMigration blueprintMigration = JsonHelper.Deserialize<BlueprintMigration.BlueprintMigration>(contenido);
                    return blueprintMigration;
                }
                else
                {
                    ManejoErrores(await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Errors.Error al ejecutar la migración del curso {blueprint_id} en Canvas", "PostMigrationAssociatedCourse", ex);
                return new BlueprintMigration.BlueprintMigration();
            }
            return new BlueprintMigration.BlueprintMigration();
        }

        public CourseCanvas.CourseCanvas ResetearCurso(string course_id)
        {
            CourseCanvas.CourseCanvas course = PostResetCourse(course_id).Result;
            return course;
        }

        private async Task<CourseCanvas.CourseCanvas> PostResetCourse(string course_id)
        {

            try
            {
                Uri uri = new Uri($"{HostName}{ConfigurationManager.AppSettings["ResetCoursePath"].Replace(Configuracions.Configuracions.CourseId, course_id)}");

                HttpResponseMessage response = await HttpClientFactory.GetClient().PostAsync(uri, null).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync();
                    CourseCanvas.CourseCanvas course = JsonHelper.Deserialize<CourseCanvas.CourseCanvas>(contenido);
                    return course;
                }
                else
                {
                    ManejoErrores(await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(string.Empty, string.Empty,$"Errors.Error al resetear el curso {course_id} en Canvas", "PostResetCourse", ex);
                return new CourseCanvas.CourseCanvas();
            }
            return new CourseCanvas.CourseCanvas();
        }

    }
}