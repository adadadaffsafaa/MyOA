define(['hbs!js/MaintainCompletionStatusList/MaintainCompletionStatusList'], function (Template) {
    var $ = Dom7;


    function render(params) {
        console.log("__________________________________________");
        console.log("进入已完成维护单下的车辆页面渲染....");
        console.log("置顶客户名称...." + params.CostomerName);
        //console.log("手机号码"+params.phone);
        //var LXR_ = "";
        var maintainDate_ = "";//当天任务日期
        //当前日期:置顶栏当天日期
        var date = new Date();
        if (params.Sameday == "当天任务") {
            var seperator1 = "-";
            var year = date.getFullYear();
            var month = date.getMonth() + 1;
            var strDate = date.getDate();
            console.log("置顶日期...." + year + "-" + month + "-" + strDate);
            maintainDate_ = year + "-" + month + "-" + strDate;
        }
        if (params.Sameday == "次日任务") {
            date.setTime(date.getTime() + 24 * 60 * 60 * 1000);
            maintainDate_ = date.getFullYear() + "-" + (date.getMonth() + 1) + "-" + date.getDate();
        }


        //将返回的容器html放在事件中
        $('.MaintainCompletionStatusList').html(Template({ CostomerName: params.CostomerName, maintainDate: maintainDate_, model: params.model }));

    }

    return {
        render: render
    };
});