using AutoMapper;
using Common;
using DTO;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Data;

namespace ProfessionalLogic
{
    public class BaseService
    {
        protected readonly ILogger<BaseService> _logger;
        protected readonly IMapper _mapper;


        public BaseService(ILogger<BaseService> logger,IMapper mapper)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public DataResult Select(DataSet result)
        {
            _logger.LogDebug($"Select started. result:{JsonConvert.SerializeObject(result)}");

            try
            {
                var dataSet = result;
                if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0] != null)
                {
                    DataResult ds = DataResult.GetDataResult(ResultSign.Success, "获取成功！", JsonConvert.SerializeObject(dataSet.Tables[0]));
                    _logger.LogDebug($"Select result:{JsonConvert.SerializeObject(ds)}");
                    return ds;
                }
                else
                {
                    _logger.LogWarning("Select returned empty or null tables.");
                    return DataResult.GetDataResult(ResultSign.Success, "获取失败！", dataSet ?? new DataSet());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Select failed with exception");
                return DataResult.GetDataResult(ResultSign.Error, ex.Message, "");
            }
        }

        public DataResult SelectByPage<T>(DataSet result) where T : class, new()
        {
            _logger.LogDebug($"SelectByPageAsync started. result:{JsonConvert.SerializeObject(result)}");

            try
            {
                var dataSet = result;
                if (dataSet?.Tables.Count > 0 && dataSet.Tables[0] != null && dataSet.Tables.Count > 1 && dataSet.Tables[1].Rows.Count != 0)
                {
                    List<T> lists = ConvertDataTable.DataTableToList<T>(dataSet.Tables[0]);
                    DTO_ModelPage<T> lastest = new DTO_ModelPage<T>()
                    {
                        lists = lists,
                        total = Convert.ToInt32(dataSet.Tables[1].Rows[0]["total"])
                    };
                    DataResult ds = DataResult.GetDataResult(ResultSign.Success, "获取成功！", lastest);
                    _logger.LogDebug($"Select result:{JsonConvert.SerializeObject(ds)}");
                    return ds;
                }
                else
                {
                    _logger.LogWarning("SelectByPageAsync returned empty or null tables.");
                    return DataResult.GetDataResult(ResultSign.Success, "获取失败！", dataSet ?? new DataSet());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SelectByPageAsync failed with exception");
                return DataResult.GetDataResult(ResultSign.Error, ex.Message, "");
            }
        }

        /// <summary>
        /// 操作
        /// </summary>
        public DataResult Operation(int? result)
        {
            try
            {
                _logger.LogDebug($"Operation(int):{JsonConvert.SerializeObject(result)}");
                DataResult ds = DataResult.GetDataResult(ResultSign.Success, "执行成功！", result);
                _logger.LogDebug($"Operation result:{JsonConvert.SerializeObject(ds)}");
                return ds;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Operation(int) failed with exception");
                return DataResult.GetDataResult(ResultSign.Error, ex.Message, "");
            }
        }

    }
}
