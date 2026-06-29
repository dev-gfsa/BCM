using Logix.Application.DTOs.Main;

namespace Logix.API.ViewModels
{
    public class SysPoliciesProcedureVM
    {
        public SysPoliciesProcedureDto SysPoliciesProcedureDto { get; set; }
        public List<SysGroupVM> SysGroupsList { get; set; }

        public SysPoliciesProcedureVM()
        {
            SysPoliciesProcedureDto = new SysPoliciesProcedureDto();
            SysGroupsList = new List<SysGroupVM>();
        }
    }
    public class SysPoliciesProcedureEditVM
    {
        public SysPoliciesProcedureEditDto SysPoliciesProcedureEditDto { get; set; }
        public List<SysGroupVM> SysGroupsList { get; set; }

        public SysPoliciesProcedureEditVM()
        {
            SysPoliciesProcedureEditDto = new SysPoliciesProcedureEditDto();
            SysGroupsList = new List<SysGroupVM>();
        }
    }
}
