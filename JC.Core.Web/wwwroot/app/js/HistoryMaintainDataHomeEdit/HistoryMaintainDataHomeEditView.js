define(['hbs!js/HistoryMaintainDataHomeEdit/HistoryMaintainDataHomeEdit'], function (Template) {
    var $ = Dom7;


    function render(params) {
		console.log("_________________view__________________");
        console.log("历史维护单详情-页面渲染....");
		console.log("根据id得到数据:"+params.model);
		console.log("当前登录用户id:"+params.userId);
		//console.log(params.GetPartsInfoList);
		
        //将返回的容器html放在事件中
        $('.HistoryMaintainDataHomeEdit').html(Template({model: params.model,userId:params.userId}));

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