define(['hbs!js/TaskAllocationList/TaskAllocationList'], function (Template) {
    var $ = Dom7;
    var Now = 0;
    var SameDay = 0;
    var Routine = 0;
																																																																																																															
    function render(params) {
        console.log("进入客户任务分配页面渲染....");
		console.log(params.JFAreaList);
		console.log("点击按钮分配标识"+params.urlHK);
		

        //将返回的容器html放在事件中
        $('.TaskAllocationList').html(Template({type:params.type,JFAreaList:params.JFAreaList,urlHK:params.urlHK,urlCar:params.urlCar}));

      bindEvents(params.bindings);
    }
	function bindEvents(bindings) {
		for (var i in bindings) {
			$(bindings[i].element).on(bindings[i].event, bindings[i].handler);
		}
	}

    return {
        render: render
    };
});