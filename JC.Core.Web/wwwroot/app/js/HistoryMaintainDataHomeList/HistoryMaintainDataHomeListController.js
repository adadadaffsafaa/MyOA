define(["app", "js/HistoryMaintainDataHomeList/HistoryMaintainDataHomeListView", "jquery"], function (app, HistoryMaintainDataHomeListView, $) {

    //定义点击
    var bindings = [

    ];

    //设置DOm7
    var $$ = Dom7;
	var Count = 0;

    //初始化
    function init(query) {
        console.log("历史维护任务列表");
        console.log("_______________Controller______________");
		console.log("开始时间"+query.timeStart);
		console.log("结束时间"+query.timeEnd);
		console.log("客户"+query.CostomerName);
		console.log("车队"+query.MotorcadeName);
		console.log("车辆"+query.CarNum);
		
		var GetMaitainList_ = GetMaitainList(app.user.id,query.timeStart,query.timeEnd,query.CostomerName,query.MotorcadeName,query.CarNum);
		console.log("列表车辆总数"+Count);
        HistoryMaintainDataHomeListView.render({
            bindings: bindings,//调用点击事件
            userId: app.user.id,
			HistoryMaitainData:JSON.parse(GetMaitainList_),
			CarCount:Count,
        });
    }

	//数据加载列表
	function GetMaitainList(id,timeStart,timeEnd,CostomerName,MotorcadeName,CarNum){
		console.log("进入数据列表加载...");
		console.log("当前用户"+id);
		var GetValue = "";//定义一个变量用来接收接口返回的结果值
		//定义变量存放拼接IP
		var ajaxUrl = app.postUrl + 'APPHistoryMaintainData/GetListWithPager?id='+id+'&timeStart=' + timeStart+"&timeEnd="+timeEnd+"&CostomerName="+CostomerName+"&MotorcadeName="+MotorcadeName+"&CarNum="+CarNum;
		//console.log("接口API:" + ajaxUrl);
		app.f7.request({
		    url: ajaxUrl,
		    method: "Post",
		    async: false,//必须要同步，而不是异步
		    success: function (data, status, xhr) {
		        //console.log("手机历史维护任务数据:" + JSON.parse(data));
		        GetValue = data;
				
				var i = 0;
				//计算列表车辆总数
				for(var k in JSON.parse(data)){
					i += 1;
				}
				//console.log("列表维护单数.."+i);
				Count = i;
		    }
		});
		return GetValue;
	}


    //将数据返回
    return {
        init: init
    };
});