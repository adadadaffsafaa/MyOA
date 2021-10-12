define(['hbs!js/personalistMaintainprocess_AddGet/personalistMaintainprocess_AddGet'], function (Template) {
    var $ = Dom7;


    function render(params) {
		console.log("__________________________________________");
        console.log("进入AddGet维护单页面渲染....");
		console.log("当前登录用户id:"+params.userId);
		
		console.log("xxxx"+params.CarAndType.carNum);
		
        //将返回的容器html放在事件中
        $('.personalistMaintainprocess_AddGet').html(Template({userId:params.userId,carNum:params.CarAndType.carNum,AbnormalType:params.CarAndType.abnormalType,GetPartsInfoList:params.GetPartsInfoList,GetSBTypeList:params.GetSBTypeList,GetWHRegionList:params.GetWHRegionList}));

		bindEvents(params.bindings);
		
    }
	
	function bindEvents(bindings) {
		console.log("进入点击view");
		for (var i in bindings) {
			$(bindings[i].element).on(bindings[i].event, bindings[i].handler);
			console.log("点击按钮的类名:"+bindings[i].element);
		}
	}

    return {
        render: render
    };
});