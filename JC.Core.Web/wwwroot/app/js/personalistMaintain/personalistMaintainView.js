define(['hbs!js/personalistMaintain/personalistMaintain'], function (Template) {
    var $ = Dom7;


    function render(params) {
        console.log("__________________________________________");
        console.log("进入维护单下的车辆页面渲染....");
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
        $('.personalistMaintain').html(Template({ CostomerName: params.CostomerName, maintainDate: maintainDate_, model: params.model }));

        // 绑定事件
        if (params.bindings) {
            bindEvents(params.bindings);
        }
    }

    function bindEvents(bindings) {
        console.log("进入点击view，绑定事件");
        for (var i in bindings) {
            $(bindings[i].element).on(bindings[i].event, bindings[i].handler);
            console.log("点击按钮的类名:" + bindings[i].element);
        }
    }

    return {
        render: render
    };
});