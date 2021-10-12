define(["app", "js/TeamMemberTaskList/TeamMemberTaskListView", "jquery"], function (app, TeamMemberTaskListView, $) {

    //定义点击
    var bindings = [{

    }];

    //初始化
    function init(query) {
        console.log("_____________________________组员任务详情-列表____________________________________");
		console.log("维护等级:"+query.Maintainlevel);
		console.log("详情维护时间:"+query.Sameday);
		console.log("技服名称:"+query.JFName);
        var GetTeamMemberTaskList_ = GetTeamMemberTaskList(query.Maintainlevel,query.Sameday,query.JFName);
		
        TeamMemberTaskListView.render({
			
            TeamMemberTaskList: JSON.parse(GetTeamMemberTaskList_),
        });
    }


    //查询客户分组及客户下车辆
    function GetTeamMemberTaskList(Maintainlevel,Sameday,JFName) {
        var KHinfo = ""
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetTeamMemberTaskListCar?Maintainlevel=' + Maintainlevel + "&Sameday=" + Sameday + "&JFName=" + JFName;//;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log(JSON.parse(data));
                KHinfo = data;
            }
        });
        return KHinfo;
    }

    //将初始化返回
    return {
        init: init
    };
});