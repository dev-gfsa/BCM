using System.Reflection;
using Logix.Application.Common;
using Logix.Application.DTOs.WA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WA;
using Logix.Application.Wrapper;


namespace Logix.Application.Services.WA
{
    public class WaWhatsappBusinessService : IWhatsappBusinessService
    {
        private readonly IWaRepositoryManager waRepositoryManager;
        private readonly ISessionHelper _session;

        public WaWhatsappBusinessService(IWaRepositoryManager waRepositoryManager, ISessionHelper session)
        {
            this.waRepositoryManager = waRepositoryManager;
            _session = session;
        }
        public async Task<IResult<WhatsappResponceDto>> SendWhatsappMessage(WhatsappBusinessDataSendDto entiry, long screen_id, CancellationToken cancellationToken = default)
        {
            try
            {
                var FacilityId = 0;
                var resultMsgTemp = await waRepositoryManager.WaTemplateMessageValueRepository.GetAll(x => x.ScreenId == screen_id && x.IsActive == true && x.IsDeleted == false && x.FacilityId == 1);

                if (resultMsgTemp == null || resultMsgTemp.Count() == 0)
                {
                    return await Result<WhatsappResponceDto>.FailAsync($"EXP in {this.GetType()}, Meesage: لايوجد قالب لهذه الشاشة");
                }
                var messageTemplate = resultMsgTemp.FirstOrDefault();

                WhatsappBusinessDataSendModel whatsappBusinessDataSendModel = new WhatsappBusinessDataSendModel();
                whatsappBusinessDataSendModel.RecipientPhoneNumber = entiry.RecipientPhoneNumber;
                whatsappBusinessDataSendModel.TextMessage = PrepareMessageUseDictinary(entiry.DataMessage, messageTemplate.Message);


                if (entiry.HasDocument)
                {
                    whatsappBusinessDataSendModel.DocumentUrl = entiry.DocumentUrl;
                    whatsappBusinessDataSendModel.Filename = entiry.DocumentUrl.Substring(entiry.DocumentUrl.LastIndexOf('/') + 1);

                    var resultt = await waRepositoryManager.WhatsappBusinessRepository.SendDocumentMessageByUrl(whatsappBusinessDataSendModel);
                    return await Result<WhatsappResponceDto>.SuccessAsync(resultt, "item added successfully");
                }

                var result = await waRepositoryManager.WhatsappBusinessRepository.SendMessage(whatsappBusinessDataSendModel);
                return await Result<WhatsappResponceDto>.SuccessAsync(result, "item added successfully");


            }
            catch (Exception exc)
            {
                return await Result<WhatsappResponceDto>.FailAsync($"EXP in {this.GetType()}, Message: {exc.Message}");


            }

        }

        public async Task<IResult<WhatsappResponceDto>> SendWhatsappDirectMessage(WhatsappBusinessDataSendDto entiry, long screen_id, CancellationToken cancellationToken = default)
        {
            try
            {
                var FacilityId = 0;
                //var resultMsgTemp = await waRepositoryManager.WaTemplateMessageValueRepository.Find(x => x.ScreenId == screen_id && x.IsActive == true && x.IsDeleted == false && x.FacilityId == FacilityId.FacilityId);

                //if (resultMsgTemp == null || resultMsgTemp.Count()==0)
                //{
                //    return await Result<WhatsappResponceDto>.FailAsync($"EXP in {this.GetType()}, Meesage: لايوجد قالب لهذه الشاشة");
                //}
                //var messageTemplate = resultMsgTemp.FirstOrDefault();

                WhatsappBusinessDataSendModel whatsappBusinessDataSendModel = new WhatsappBusinessDataSendModel();
                whatsappBusinessDataSendModel.RecipientPhoneNumber = entiry.RecipientPhoneNumber;
                whatsappBusinessDataSendModel.TextMessage = PrepareMessageUseDictinary(entiry.DataMessage, entiry.Message);


                if (entiry.HasDocument)
                {
                    whatsappBusinessDataSendModel.DocumentUrl = entiry.DocumentUrl;
                    whatsappBusinessDataSendModel.Filename = entiry.DocumentUrl.Substring(entiry.DocumentUrl.LastIndexOf('/') + 1);

                    var resultt = await waRepositoryManager.WhatsappBusinessRepository.SendDocumentMessageByUrl(whatsappBusinessDataSendModel);
                    return await Result<WhatsappResponceDto>.SuccessAsync(resultt, "item added successfully");
                }

                var result = await waRepositoryManager.WhatsappBusinessRepository.SendMessage(whatsappBusinessDataSendModel);
                return await Result<WhatsappResponceDto>.SuccessAsync(result, "item added successfully");


            }
            catch (Exception exc)
            {
                return await Result<WhatsappResponceDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");


            }

        }

        static string PrepareMessageUseDictinary(object dataMessage, string message)
        {
            Dictionary<string, object> dictionary = ObjectToDictionary(dataMessage);
            foreach (var kvp in dictionary)
            {
                if (kvp.Value != null)
                {
                    message = message.Replace("{{" + kvp.Key + "}}", kvp.Value.ToString());

                }

            }


            return message;
        }



        static Dictionary<string, object> ObjectToDictionary(object obj)
        {
            Type type = obj.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            Dictionary<string, object> dictionary = new Dictionary<string, object>();

            foreach (PropertyInfo property in properties)
            {
                string propertyName = property.Name;
                object propertyValue = property.GetValue(obj);

                dictionary.Add(propertyName, propertyValue);
            }

            return dictionary;
        }



    }
}
