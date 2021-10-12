define(['hbs!js/personalistMaintainprocess_Add/personalistMaintainprocess_Add'], function (Template) {
    var $ = Dom7;


    function render(params) {
		console.log("__________________________________________");
        console.log("进入Add维护单页面渲染....");
		console.log("当前登录用户id:"+params.userId);
		
		
        //将返回的容器html放在事件中
        $('.personalistMaintainprocess_Add').html(Template({userId:params.userId,GetPartsInfoList:params.GetPartsInfoList,GetSBTypeList:params.GetSBTypeList,GetWHRegionList:params.GetWHRegionList}));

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