using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Model
{
    public class ResponseWorkflow
    {
        public string id { get; set; }
    }
    public class NintexWorkflowCloud
    {
        public string url { get; set; }
        public NWCParamModel param { get; set; }
    }

    public class NWCParamModel
    {
        public StartData startData { get; set; }
        //public Options options { get; set; }
    }
    public class StartData
    {
        public int se_headerid { get; set; }
        public int se_itemid { get; set; }
        public string se_tablename { get; set; }
        public string se_modulecode { get; set; }
        public string se_listname { get; set; }
        public string se_ponumber { get; set; }

    }
    public class Options
    {
        public string callbackUrl { get; set; }
        public string instanceToken { get; set; }
    }

    #region Workflow to get attachment from SF

    public class GetAttachmentFromSFParam
    {
        public ParamStartData startData { get; set; }
    }

    public class ParamStartData
    {
        public string se_ponumber { get; set; }
    }

    public class GetAttachmentFromSF
    {
        public string url { get; set; }
        public GetAttachmentFromSFParam param { get; set; }
    }

    #endregion
}
