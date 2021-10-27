define(['app'], function (app) {

    //定义model，类似于Entity实体
    function AbnormalRegistration(values) {
        values = values || {};
        this.id = values['id'] || app.utils.generateGUID();

        this.CarNum = values['CarNum'] || '';//车牌
        this.CKSimInfoID = values['CKSimInfoID'] || '';//维护跟进表id
        this.AbnormalType = values['AbnormalType'] || '';//异常类型
        this.AbnormalSituation = values['AbnormalSituation'] || '';//异常情况
        this.NexTimeOfAppointment = values['NexTimeOfAppointment'] || '';//下次预约时间
        this.TechnicalProposal = values['TechnicalProposal'] || '';//技术建议
        this.GPSAddress = values['GPSAddress'] || '';//定位地址
        this.ImgUrl = values['Image'] || '';//图片路径

    }

    return AbnormalRegistration;
});