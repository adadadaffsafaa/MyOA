define(["app", "js/TeamMemberTask_NextDay/TeamMemberTask_NextDayView", "jquery"], function (app, TeamMemberTask_NextDayView, $) {

    //定义点击
    var bindings = [
    ];

    //设置DOm7
    var $$ = Dom7;

    //初始化
    function init(query) {
        console.log("_____________________________组员次日任务初始化____________________________________");
		console.log(query.JFName);
		console.log(query.Sameday);
		$("#CRJFName").text(query.JFName+"次日维护任务");

		var jsonvalue = GetNextDayTeamMemberTask(query.Sameday,query.JFName);

        TeamMemberTask_NextDayView.render({
			jsonvalue: jsonvalue,
			JFName:query.JFName,
			Sameday:query.Sameday,
        });
    }

    //获取维护任务事件
    function GetNextDayTeamMemberTask(Sameday,JFName) {
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetTeamMemberTask?Sameday=' + Sameday+"&JFName="+JFName;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log(data);
                GetValue = data;
            }
        });
        return GetValue;
    }


    //将数据返回
    return {
        init: init
    };
});