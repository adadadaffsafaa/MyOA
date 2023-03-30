//关闭当前页面
function btnBack() {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
};

//下载付款申请
function ExportExcal() {
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    layer.msg("正在导出...");
    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/IndustryCustomerRecorded/Download',	//这是后端接口的url
        data: { IndustryCustomerAccountId: industryCustomerAccountId },
        success: function (data) {
            if (data) {
                layer.msg("导出完毕");
                window.location.href = "/UploadFile/" + data;//数据的文件路径
            }
        }
    });
};

$(document).ready(function () {
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
   
    var arr = [];
    $.ajax({
        type: 'POST',
        url: "/IndustryCustomerRecorded/GetListSelect",	//这是后端接口的url
        dataType: 'json',
        traditional: true,
        data: { industryCustomerAccountId: industryCustomerAccountId },
        async: false,
        success: function (res) {
            res.forEach(element => {
                let obj = Object.create(null);
                obj.MotorCade = element.motorCade;
                obj.CarNum = element.carNum;
                obj.TerminalID = element.terminalID;
                //对服务初始时间跟截至时间进行格式化只保留年月日
                let ServiceBeginTime = '';
                let ServiceEndTime = '';
                if (element.serviceEndTime != null && element.serviceBeginTime != null) {
                    ServiceBeginTime = "'" + element.serviceBeginTime + "'";
                    ServiceEndTime = "'" + element.serviceEndTime + "'";
                    ServiceBeginTime = /\d{4}-\d{1,2}-\d{1,2}/g.exec(ServiceBeginTime)[0];
                    ServiceEndTime = /\d{4}-\d{1,2}-\d{1,2}/g.exec(ServiceEndTime)[0];
                }
                obj.ServiceBeginTime = ServiceBeginTime;
                obj.ServiceEndTime = ServiceEndTime;
                obj.Month = element.month;
                obj.ServiceFee = element.serviceFee;
                obj.InstallFee = element.installFee;
                obj.Money = element.money;
                obj.PreferentialAmount = element.preferentialAmount;
                obj.PreferentialMonths = element.preferentialMonths;
                obj.Remarks = element.remarks;
                obj.Id = element.id;
                arr.push(obj);
            });
         },
     });
    //动态生成表单
    var str = "";
    var sum = 1;
    arr.forEach(function (a) {
        str += "<tr >";
        str += "<td style='height: 35px;text-align: center; border:1px solid #dedede; '>" + sum + "</td>";
        for (var key in a) {
            a[key] = (a[key] == null) ? " " : a[key];
            if (key != "Id") {
                str += "<td style='height: 35px;text-align: center; border:1px solid #dedede;  '>" + a[key] + "</td>";
            }
        }
        sum++;
        str += "</tr>";
    });
    //将创建好的内容放入tbody标签内
    $("#J_TbData").html(str);

});